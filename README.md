# Mini PideYa

**Tarea 5 · AYD1 · Grupo 8**

Esta es una versión pequeña de PideYa para la cafetería. El estudiante elige productos del menú, confirma su pedido y puede revisar los pedidos que hizo hoy.

## Historias de usuario

### HU-01 · Armar pedido

Como estudiante, quiero armar un pedido con productos del menú, para recogerlo sin hacer cola.

- El menú muestra los productos activos y sus precios.
- Se pueden elegir varias unidades de cada producto. En este proyecto usamos un límite de 10 por producto.
- Para confirmar hay que elegir al menos un producto.
- El total se calcula en el servidor con la cantidad y el precio de cada producto.
- Después de guardar, la página lleva al detalle del pedido. Al recargar el detalle no se vuelve a guardar.

### HU-05 · Mis pedidos

Como estudiante, quiero ver mis pedidos de hoy con su estado y total, para saber cuándo recogerlos.

- Solo aparecen los pedidos del carné que ingresó.
- Se muestran del más reciente al más antiguo.
- Cada pedido muestra su estado y total.
- Si está listo, aparece «¡Pasa a recoger!».
- Si no hay pedidos, se muestra un mensaje.

Las historias salen de la Unidad 5, parte 1, páginas 6 y 11, y de la Unidad 6, página 23. El ejemplo del total está en la página 6 de la Unidad 5.

## Cómo ejecutarlo

Se necesita el SDK de **.NET 10**. Desde la carpeta donde está `PideYa.slnx`, ejecute

```bash
dotnet restore PideYa.slnx
dotnet build PideYa.slnx
dotnet run --project src/PideYa.Web --no-launch-profile --urls http://localhost:5080
```

Abra [http://localhost:5080](http://localhost:5080). La primera vez se aplican las migraciones y se crean el menú y los pedidos de ejemplo. La base queda en `pideya.db`, en la carpeta desde donde se ejecuta el comando.

Para probar el seguimiento, ingrese con **20260001**. En una base nueva ese carné tiene un pedido pendiente y otro listo. El carné **20260002** tiene otro pedido. Con cualquier carné nuevo de 4 a 12 dígitos se puede probar el mensaje sin pedidos.

El acceso por carné es una simulación para la tarea. En un sistema real habría que verificar la identidad del estudiante. Los pedidos de ejemplo se crean una sola vez y el listado muestra el día actual de Guatemala.

## Cómo está organizado

- `PideYa.Web` contiene el controlador, los formularios y las vistas Razor.
- `PideYa.Application` contiene el servicio y los contratos para consultar y guardar pedidos.
- `PideYa.Domain` contiene las clases del pedido y sus reglas.
- `PideYa.Infrastructure` contiene EF Core, el repositorio y las migraciones de SQLite.

El formulario valida las cantidades y pide una confirmación antes de guardar. El flujo usa **Post/Redirect/Get**. El servidor toma los precios del menú y el carné de la sesión.

## Trazabilidad

| Historia | Código principal | Qué se comprueba |
| --- | --- | --- |
| HU-01 | [PedidosController](src/PideYa.Web/Controllers/PedidosController.cs), [Crear.cshtml](src/PideYa.Web/Views/Pedidos/Crear.cshtml), [PedidoService](src/PideYa.Application/PedidoService.cs), [Pedido](src/PideYa.Domain/Pedido.cs) | Validación, cálculo del total, guardado y redirección al detalle. |
| HU-05 | [PedidosController](src/PideYa.Web/Controllers/PedidosController.cs), [MisPedidos.cshtml](src/PideYa.Web/Views/Pedidos/MisPedidos.cshtml), [PedidoRepositoryEf](src/PideYa.Infrastructure/PedidoRepositoryEf.cs) | Carné, fecha, orden, estado, total y mensaje de recogida. |

## Diagramas

El [PDF con los tres diagramas](docs/Diagramas-Mini-PideYa.pdf) incluye clases MVC, componentes y despliegue local. Los archivos editables de Graphviz y sus versiones SVG están en [docs/diagramas](docs/diagramas).

Para volver a generar el PDF se necesita Graphviz, Python con `reportlab` y `pypdf`, y la fuente DejaVu Sans en la ruta indicada en el script.

```bash
python3 docs/diagramas/generar_pdf.py
```

## Pruebas

El siguiente comando levanta la aplicación con una base temporal y prueba las dos historias, la validación, la redirección y la separación por carné.

```bash
python3 tests/smoke.py
```

Los pagos y la pantalla de cocina quedan fuera de esta entrega. Los datos de ejemplo incluyen un pedido listo para revisar el aviso de HU-05.
