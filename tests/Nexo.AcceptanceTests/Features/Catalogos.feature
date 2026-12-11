# language: es
@Aceptacion @Catalogos
Característica: Mantenimientos de organización y empleados de la segunda iteración
  Las operaciones preservan permisos, integridad e historial dentro de la copia local.

  @HU05 @A03
  Escenario: Dar de alta un empleado no crea una cuenta de acceso
    Dado un catálogo nuevo con sesión de "ana"
    Cuando doy de alta el empleado con código "NUEVO"
    Entonces existe el empleado sin cuenta vinculada y siguen existiendo dos cuentas

  @HU03 @A05
  Escenario: Carlos no puede crear empleados mediante una petición directa
    Dado un catálogo nuevo con sesión de "carlos"
    Cuando doy de alta el empleado con código "NOAUTORIZADO"
    Entonces el servidor deniega la operación y el catálogo permanece sin cambios

  @HU05 @A04
  Escenario: Una solicitud activa impide dar de baja al empleado
    Dado un catálogo nuevo con sesión de "ana"
    Cuando solicito la baja de Carlos con el formulario válido
    Entonces la baja queda bloqueada y se conservan el empleado y sus solicitudes

  @HU01 @HU04 @A06
  Escenario: El nombre de la organización se conserva después del reinicio
    Dado un catálogo nuevo con sesión de "ana"
    Cuando cambio el nombre de la organización a "Oficina persistida"
    Y reinicio el servidor del catálogo con la misma carpeta
    Entonces la organización conserva el identificador y el nombre "Oficina persistida"
