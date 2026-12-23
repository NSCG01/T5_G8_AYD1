"""Prueba las dos historias con una base temporal. Requiere .NET 10."""
from html.parser import HTMLParser
from http.cookiejar import CookieJar
from pathlib import Path
from urllib import error, parse, request
import os
import socket
import sqlite3
import subprocess
import tempfile
import time
import unittest

ROOT = Path(__file__).resolve().parents[1]


class Forms(HTMLParser):
    def __init__(self, html):
        super().__init__()
        self.forms = {}
        self.current = None
        self.feed(html)

    def handle_starttag(self, tag, attrs):
        a = dict(attrs)
        if tag == "form":
            self.current = a.get("action", "")
            self.forms[self.current] = {}
        elif tag == "input" and self.current and "name" in a:
            self.forms[self.current][a["name"]] = a.get("value", "")

    def handle_endtag(self, tag):
        if tag == "form":
            self.current = None


class NoRedirect(request.HTTPRedirectHandler):
    def redirect_request(self, *args, **kwargs):
        return None


class Client:
    def __init__(self, base):
        self.base = base
        self.http = request.build_opener(request.HTTPCookieProcessor(CookieJar()), NoRedirect())

    def send(self, path, data=None):
        body = parse.urlencode(data).encode() if data is not None else None
        try:
            response = self.http.open(self.base + path, body, timeout=10)
        except error.HTTPError as exc:
            response = exc
        return response.status, response.headers, response.read().decode("utf-8")

    def token(self, path, action):
        status, _, html = self.send(path)
        if status != 200:
            raise AssertionError(f"{path}: HTTP {status}")
        forms = Forms(html).forms
        return (forms.get(action) or forms.get("/") or {})["__RequestVerificationToken"]

    def login(self, carne):
        token = self.token("/Cuenta/Entrar", "/Cuenta/Entrar")
        return self.send("/Cuenta/Entrar", {"Carne": carne, "__RequestVerificationToken": token})


class HistoriasTest(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.tmp = tempfile.TemporaryDirectory()
        cls.db = str(Path(cls.tmp.name) / "prueba.db")
        with socket.socket() as sock:
            sock.bind(("127.0.0.1", 0))
            port = sock.getsockname()[1]
        cls.base = f"http://127.0.0.1:{port}"
        env = os.environ | {"ASPNETCORE_ENVIRONMENT": "Development",
                            "ConnectionStrings__PideYa": f"Data Source={cls.db}"}
        cls.log = open(Path(cls.tmp.name) / "servidor.log", "w+")
        cls.proc = subprocess.Popen(
            ["dotnet", "run", "--project", "src/PideYa.Web", "--no-launch-profile",
             "--urls", cls.base], cwd=ROOT, env=env, stdout=cls.log, stderr=subprocess.STDOUT)
        for _ in range(120):
            if cls.proc.poll() is not None:
                break
            try:
                if Client(cls.base).send("/Cuenta/Entrar")[0] == 200:
                    return
            except (OSError, error.URLError):
                pass
            time.sleep(0.5)
        cls.proc.terminate()
        cls.proc.wait()
        cls.log.seek(0)
        raise RuntimeError("No inició la aplicación: " + cls.log.read()[-4000:])

    @classmethod
    def tearDownClass(cls):
        cls.proc.terminate()
        cls.proc.wait(timeout=15)
        cls.log.close()
        cls.tmp.cleanup()

    def test_historias_y_validaciones(self):
        c = Client(self.base)
        self.assertEqual(c.send("/Pedidos/MisPedidos")[0], 302)
        self.assertEqual(c.login("abc")[0], 200)
        self.assertEqual(c.login("20260001")[0], 302)
        status, _, html = c.send("/Pedidos/MisPedidos")
        self.assertEqual(status, 200)
        self.assertIn("¡Pasa a recoger!", html)
        self.assertIn("Q 34.00", html)
        self.assertEqual(html.count("Pedido #"), 2)
        self.assertLess(html.index("Pendiente"), html.index("¡Pasa a recoger!"))

        token = c.token("/Pedidos/Crear", "/Pedidos/Crear")
        form = {"__RequestVerificationToken": token}
        for i, pid in enumerate([1, 2, 3]):
            form[f"Productos[{i}].ProductoId"] = str(pid)
            form[f"Productos[{i}].Cantidad"] = "0"
        self.assertEqual(c.send("/Pedidos/Crear", form)[0], 200)
        self.assertEqual(c.send("/Pedidos/Crear", {"Productos[0].ProductoId": "1"})[0], 400)
        form["Productos[0].Cantidad"] = "11"
        self.assertEqual(c.send("/Pedidos/Crear", form)[0], 200)
        form["Productos[0].Cantidad"] = "2"
        form["Productos[1].ProductoId"] = "9999"
        self.assertEqual(c.send("/Pedidos/Crear", form)[0], 200)
        form["Productos[1].ProductoId"] = "1"
        self.assertEqual(c.send("/Pedidos/Crear", form)[0], 200)

        # El servidor usa los precios del menú aunque el formulario envíe otros.
        form["Productos[1].ProductoId"] = "2"
        form["Productos[1].Cantidad"] = "1"
        form["Productos[0].Precio"] = "0.01"
        status, headers, _ = c.send("/Pedidos/Crear", form)
        self.assertEqual(status, 302)
        location = headers["Location"]
        self.assertTrue(location.startswith("/Pedidos/Detalle/"))
        self.assertIn("Q 34.00", c.send(location)[2])
        self.assertEqual(c.send(location)[0], 200)
        with sqlite3.connect(self.db) as db:
            self.assertEqual(db.execute("SELECT count(*) FROM Pedidos WHERE Carne='20260001'").fetchone()[0], 3)
            # Un pedido de ayer no debe aparecer en el listado de hoy.
            db.execute("INSERT INTO Pedidos (Carne, FechaUtc, Estado) VALUES (?, datetime('now','-2 days'), ?)",
                       ("20260001", "Pendiente"))
        html = c.send("/Pedidos/MisPedidos")[2]
        self.assertEqual(html.count("Pedido #"), 3)

        other = Client(self.base)
        self.assertEqual(other.login("20260002")[0], 302)
        self.assertEqual(other.send(location)[0], 404)
        empty = Client(self.base)
        self.assertEqual(empty.login("20260003")[0], 302)
        self.assertIn("Aún no tienes pedidos hoy.", empty.send("/Pedidos/MisPedidos")[2])


if __name__ == "__main__":
    unittest.main(verbosity=2)
