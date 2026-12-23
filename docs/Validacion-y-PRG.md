# Validación y flujo del formulario

## Al abrir el formulario

La acción GET carga los productos activos y sus precios. El estudiante escribe la cantidad de cada producto y confirma el pedido.

## Al confirmar

La acción POST valida el formulario y el token antifalsificación. El servicio comprueba las cantidades y consulta el menú del servidor para calcular el total. El carné sale de la sesión.

Si hay errores, la página vuelve a mostrar el formulario. Si todo está bien, se guarda el pedido y se redirige al detalle con una solicitud GET.

Este flujo se conoce como Post/Redirect/Get. Al recargar el detalle, el navegador repite el GET y el pedido no se vuelve a guardar.

## Ejemplo para revisar

Con dos cafés de Q 8.00 y un sándwich de Q 18.00, el total es Q 34.00. Si todas las cantidades están en cero, el formulario debe mostrar un error.

Las pruebas de `tests/smoke.py` revisan el total, la redirección y que otro carné no pueda abrir el detalle.
