# language: es
Característica: Equipos de la oficina
  Los equipos se mantienen sin editar las pertenencias precargadas.

  Escenario: Alta de un equipo sin crear personas ni cuentas
    Dado un catálogo de equipos con sesión de "ana"
    Cuando registro el equipo "NUEVO" con nombre "Equipo de Sevilla"
    Entonces el equipo queda guardado sin miembros ni cuentas nuevas

  Escenario: Un empleado no puede crear equipos por acceso directo
    Dado un catálogo de equipos con sesión de "carlos"
    Cuando registro el equipo "NUEVO" con nombre "Equipo de Sevilla"
    Entonces el servidor deniega el alta del equipo y conserva los datos

  Escenario: Las pertenencias activas impiden la baja del equipo
    Dado un catálogo de equipos con sesión de "ana"
    Cuando solicito la baja del equipo Nexo
    Entonces la baja del equipo se bloquea y Carlos y Ana conservan su pertenencia
