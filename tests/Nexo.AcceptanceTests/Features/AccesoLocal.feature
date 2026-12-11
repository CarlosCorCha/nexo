# language: es
@Aceptacion
Característica: Acceso local con los dos perfiles aprobados
  El evaluador puede utilizar las cuentas ficticias y comprobar sus permisos.

  @HU02
  Esquema del escenario: Cada cuenta consulta su propio perfil
    Dado que Nexo utiliza una carpeta de datos nueva
    Cuando inicio sesión como "<usuario>" con la contraseña de demostración
    Entonces mi perfil muestra el rol "<rol>" y mi correo "<correo>"

    Ejemplos:
      | usuario | rol           | correo           |
      | carlos  | Empleado      | carlos@nexo.local |
      | ana     | Administrador | ana@nexo.local    |

  @HU03
  Escenario: Un empleado no accede directamente a Administración
    Dado que he iniciado sesión como "carlos"
    Cuando abro directamente Administración
    Entonces recibo acceso denegado sin datos de administración

  @HU02
  Escenario: Unas credenciales incorrectas no crean una sesión
    Dado que Nexo utiliza una carpeta de datos nueva
    Cuando intento entrar como Carlos con una contraseña incorrecta
    Entonces aparece el mensaje genérico de credenciales
    Y el perfil continúa exigiendo autenticación

  @HU02
  Escenario: Salir impide volver a consultar el perfil protegido
    Dado que he iniciado sesión como "carlos"
    Cuando cierro la sesión con el formulario válido
    Entonces el perfil continúa exigiendo autenticación

  @HU01
  Escenario: Reiniciar conserva la sesión y el último acceso guardado
    Dado que he iniciado sesión como "carlos"
    Y he consultado mi perfil y su último acceso guardado
    Cuando reinicio Nexo con la misma carpeta de datos
    Entonces consulto mi perfil sin autenticarme otra vez
    Y se conserva el último acceso mostrado antes del reinicio
