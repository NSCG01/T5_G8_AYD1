"""Genera el PDF y los SVG desde los archivos de Graphviz."""
from io import BytesIO
from pathlib import Path
import subprocess
import tempfile

from pypdf import PdfReader, PdfWriter, Transformation
from reportlab.lib.colors import HexColor
from reportlab.lib.pagesizes import A3, landscape
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen import canvas
from reportlab.lib.utils import simpleSplit

HERE = Path(__file__).resolve().parent
FONT_DIR = Path("/usr/share/fonts/truetype/dejavu")
pdfmetrics.registerFont(TTFont("DejaVu", str(FONT_DIR / "DejaVuSans.ttf")))
pdfmetrics.registerFont(TTFont("DejaVuBold", str(FONT_DIR / "DejaVuSans-Bold.ttf")))

PAGES = [
    ("01-clases-mvc", "Clases MVC", "Cómo se conectan las vistas, el controlador y el modelo.",
     [("Lectura", "La flecha discontinua indica una dependencia. El triángulo vacío indica una implementación."),
      ("Pedido", "El pedido contiene sus líneas. Cada línea conserva el nombre y el precio del producto al confirmar."),
      ("Alcance", "Se muestran las clases principales de HU-01 y HU-05. Los DTO llevan los datos a las vistas.")]),
    ("02-componentes", "Componentes", "Las flechas muestran las referencias entre proyectos .NET.",
     [("Web", "Recibe las solicitudes y presenta las vistas Razor."),
      ("Aplicación y dominio", "Los servicios coordinan los casos de uso. El dominio guarda las reglas del pedido."),
      ("Infraestructura", "Implementa el repositorio con EF Core y SQLite.")]),
    ("03-despliegue", "Despliegue", "Entorno local usado para ejecutar la aplicación.",
     [("Navegador", "El estudiante entra por HTTP en la dirección local de la aplicación."),
      ("Servidor local", "Kestrel ejecuta la aplicación ASP.NET Core y sus bibliotecas en el mismo proceso."),
      ("Datos", "SQLite guarda los datos en un archivo del equipo que ejecuta la aplicación.")]),
]

def background(title, subtitle, notes, number):
    width, height = landscape(A3)
    buf = BytesIO()
    c = canvas.Canvas(buf, pagesize=(width, height))
    c.setFillColor(HexColor("#ffffff")); c.rect(0, 0, width, height, fill=1, stroke=0)
    c.setFillColor(HexColor("#174c3e")); c.rect(0, height-12, width, 12, fill=1, stroke=0)
    c.setFont("DejaVuBold", 12); c.setFillColor(HexColor("#28634f"))
    c.drawString(42, height-45, "MINI PIDEYA  /  GRUPO 8  /  AYD1")
    c.setFont("DejaVuBold", 29); c.setFillColor(HexColor("#24312d"))
    c.drawString(42, height-83, title)
    c.setFont("DejaVu", 12); c.setFillColor(HexColor("#53645d"))
    c.drawString(42, height-108, subtitle)
    c.setStrokeColor(HexColor("#d8e1da")); c.line(42, height-125, width-42, height-125)
    x, y, w = 920, height-160, width-962
    c.setFillColor(HexColor("#f3f5f1")); c.roundRect(x-14, 80, w+14, height-230, 14, fill=1, stroke=0)
    for heading, body in notes:
        c.setFont("DejaVuBold", 13); c.setFillColor(HexColor("#174c3e"))
        c.drawString(x, y, heading); y -= 23
        c.setFont("DejaVu", 11); c.setFillColor(HexColor("#354a43"))
        for line in simpleSplit(body, "DejaVu", 11, w-12):
            c.drawString(x, y, line); y -= 17
        y -= 30
    c.setStrokeColor(HexColor("#d8e1da")); c.line(42, 58, width-42, 58)
    c.setFont("DejaVu", 10); c.setFillColor(HexColor("#53645d"))
    c.drawString(42, 35, "Tarea 5 · Construcción e implementación del software")
    c.drawRightString(width-42, 35, f"{number} / 3")
    c.showPage(); c.save(); buf.seek(0)
    return PdfReader(buf).pages[0]

def main():
    writer = PdfWriter()
    with tempfile.TemporaryDirectory() as tmp:
        for number, (stem, title, subtitle, notes) in enumerate(PAGES, 1):
            source = HERE / (stem + ".dot")
            subprocess.run(["dot", "-Tsvg", str(source), "-o", str(HERE / (stem + ".svg"))], check=True)
            pdf = Path(tmp) / (stem + ".pdf")
            subprocess.run(["dot", "-Tpdf", str(source), "-o", str(pdf)], check=True)
            diagram = PdfReader(str(pdf)).pages[0]
            page = background(title, subtitle, notes, number)
            dw, dh = float(diagram.mediabox.width), float(diagram.mediabox.height)
            # Área disponible para el gráfico, con espacio para las notas.
            scale = min(845 / dw, 625 / dh, 1.35)
            x = 42 + (845 - dw * scale) / 2
            y = 72 + (625 - dh * scale) / 2
            page.merge_transformed_page(diagram, Transformation().scale(scale).translate(x, y))
            writer.add_page(page)
        writer.add_metadata({"/Title": "Mini PideYa - Diagramas", "/Author": "Grupo 8"})
        with (HERE.parent / "Diagramas-Mini-PideYa.pdf").open("wb") as stream:
            writer.write(stream)

if __name__ == "__main__":
    main()
