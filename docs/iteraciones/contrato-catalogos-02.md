# Contrato del incremento de catálogos

Preparado el 2/12/2026, antes de implementar las operaciones.
Este trabajo desarrolla las tareas seleccionadas de la segunda iteración; no incorpora otros mantenimientos.

- Ana puede consultar, crear, modificar y dar de baja lógicamente organizaciones y empleados.
- Carlos y las sesiones anónimas no reciben los datos de administración ni pueden modificarlos por peticiones directas.
- Solo existe una organización activa. Las altas de empleados requieren una organización activa y, si se indica departamento, este pertenece a ella y está activo.
- El código de empleado se canoniza y es único dentro de la organización, también frente a solicitudes simultáneas. Crear empleados no crea cuentas ni permite asignar perfiles.
- No se permite la baja de una organización con relaciones activas, ni la de empleados con solicitudes o pertenencias activas. Se conserva el historial.
- Las ediciones y bajas incluyen la versión leída: un formulario antiguo no sobrescribe cambios posteriores.
- La autorización se aplica en las páginas y en los servicios de escritura. Los formularios utilizan antifalsificación, validación de campos y consultas parametrizadas de EF.
- Cada operación de escritura lee y modifica dentro de una transacción SQLite; las restricciones de la base son la última protección frente a duplicados y concurrencia.
- El restablecimiento de demostración es una operación de administración separada, requiere confirmación explícita y conserva las cuentas. Permite escenario completo u organización aislada para probar sus bajas.
- El arranque ordinario no restablece los datos; el paquete de revisión usa una carpeta de datos separada de la entrega I01.1.

La validación cubrirá A01–A09, errores, permisos, concurrencia, separación empleado/cuenta y reinicio.
Las pruebas técnicas, las capturas del recorrido y la revisión personal se registrarán por separado.
La revisión personal está prevista el 11/12 y el cierre el 14/12; no se anticipan ni se atribuyen horas personales a la automatización.
