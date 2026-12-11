# Modelo de datos de Nexo

Versión inicial del 2/12/2026, pendiente de revisión personal. Fuentes preparadas en local; publicación del código pendiente de autorización expresa para las cuentas ficticias de demostración.

El diseño cubre los 25 mantenimientos aprobados. Se conserva el esquema del prototipo y sus datos de prueba. En el avance posterior del 2/12, las pantallas de organización y empleados están preparadas para revisión; el circuito de reservas sigue pendiente. Las tablas auxiliares o de apoyo no incorporan nuevos mantenimientos programados.

## Responsabilidades y contratos

- Razor Pages recoge datos y aplica autorización; los servicios de aplicación validarán operaciones y relaciones activas.
- El contexto conserva claves, referencias, índices únicos y versiones de concurrencia. SQLite aporta la última protección frente a peticiones simultáneas.
- La nueva migración amplía el esquema de acceso sin recrear cuentas.
- La inicialización de demostración utiliza un marcador persistente. El arranque normal conserva fechas, modificaciones y bajas.
- Las reservas precargadas son escenarios de datos. No acreditan creación, confirmación, cancelación, caducidad ni asignación automática desde la aplicación.
- Un empleado puede existir sin cuenta; las dos cuentas de acceso siguen precargadas.

## Relaciones del prototipo

```mermaid
erDiagram
    Organizations ||--o{ Sites : contiene
    Sites ||--o{ Floors : contiene
    Floors ||--o{ Zones : contiene
    Zones ||--o{ Desks : contiene
    Organizations ||--o{ Departments : agrupa
    Organizations ||--o{ Employees : emplea
    Departments o|--o{ Employees : adscribe
    Organizations ||--o{ Teams : agrupa
    Teams ||--o{ TeamMemberships : incluye
    Employees ||--o{ TeamMemberships : pertenece
    AspNetUsers o|--o| Employees : vincula
    Employees ||--o{ ReservationRequests : solicita
    Zones ||--o{ ReservationRequests : recibe
    Desks o|--o{ ReservationRequests : asigna
    ReservationRequests ||--o{ ReservationEvents : registra
    ReservationRequests ||--o{ InternalNotices : origina
```

## Diccionario y normalización

Los identificadores referenciados se guardan mediante claves foráneas. Los nombres no se repiten en las entidades dependientes. Las relaciones y colecciones del diseño se descomponen en tablas auxiliares. Cada fila siguiente declara claves y dependencias; los puntos suspensivos de Identity remiten al esquema estándar del proveedor.

Convenciones del esquema implementado: `Id` y las referencias de dominio son enteros (`INTEGER` en SQLite); las referencias a cuentas de Identity son texto. Los nombres, códigos y direcciones son `TEXT` con límites y obligatoriedad definidos en la configuración EF. `IsActive` e `IsEnabled` son booleanos almacenados como enteros; `Revision` es un entero de concurrencia. `Day` usa `DateOnly` (fecha ISO) y los instantes usan `DateTime` UTC. `Status` es el entero restringido del estado. `?` indica un valor opcional. Los tipos y restricciones del diseño todavía no implementado son provisionales y se validarán en su iteración.

| Código | Mantenimiento | Tablas | Claves candidatas y dependencias | Decisión |
|---|---|---|---|---|
| C01 | Organización | Organizations | Id; Id → Name, IsActive, Revision | Una organización activa como máximo; nombre obligatorio. |
| C02 | Sedes | Sites | Id; (OrganizationId, Code); Id → OrganizationId, Code, Name, TimeZoneId, IsActive | Pertenece a una organización; no repite sus datos. |
| C03 | Plantas | Floors | Id; (SiteId, Code); Id → SiteId, Code, Name, IsActive | La organización se obtiene por la sede. |
| C04 | Zonas | Zones | Id; (FloorId, Code); Id → FloorId, Code, Name, IsActive | La sede se obtiene por la planta. |
| C05 | Departamentos | Departments | Id; (OrganizationId, Code); Id → OrganizationId, Code, Name, IsActive | La pertenencia a organización se valida también al asignar empleados. |
| C06 | Empleados | Employees | Id; (OrganizationId, Code); UserAccountId cuando existe; Id → OrganizationId, DepartmentId?, Code, DisplayName, Email, UserAccountId?, IsActive, Revision | Code se guarda en una única forma canónica: sin espacios extremos y en mayúsculas invariantes. La cuenta es opcional; el alta de empleado no crea credenciales. |
| C07 | Equipos | Teams | Id; (OrganizationId, Code); Id → OrganizationId, Code, Name, IsActive, Revision | Sin listas de miembros dentro de un campo. |
| C08 | Miembros de equipo | TeamMemberships | Id; (TeamId, EmployeeId); Id → TeamId, EmployeeId, IsActive | Relación entre equipo y empleado; la coherencia organizativa corresponde al servicio de aplicación. |
| C09 | Calendarios | Calendars / CalendarDays | Id; (SiteId, Code); Id → SiteId, Code, Name, IsActive; (CalendarId, Weekday) → StartMinutes, EndMinutes | Diseño: días del calendario en filas auxiliares, no listas de valores. |
| C10 | Disponibilidades | Availabilities | Id; (EmployeeId, Day); Id → EmployeeId, Day, IsAvailable, StartMinutes?, EndMinutes?, Reason? | Diseño: excepciones diarias; el calendario ordinario se consulta por relación. |
| C11 | Puestos | Desks | Id; Code; PositionKey; Id → ZoneId, Code, PositionKey, IsEnabled, IsActive, Revision | La posición corresponde al SVG preparado; no almacena geometría editable. |
| C12 | Salas | Rooms | Id; (ZoneId, Code); Id → ZoneId, Code, Name, Capacity, IsActive | Diseño: capacidad positiva y pertenencia a una zona. |
| C13 | Tipos de equipamiento | EquipmentTypes | Id; (OrganizationId, Code); Id → OrganizationId, Code, Name, IsActive | Diseño: separa tipo y unidad de equipamiento. |
| C14 | Elementos de equipamiento | EquipmentElements | Id; SerialNumber; Id → TypeId, SerialNumber, Name, IsActive | Diseño: una unidad referencia su tipo. |
| C15 | Dotaciones | Endowments | Id; ElementId para una dotación activa; Id → ElementId, DeskId?, RoomId?, StartDate, EndDate? | Diseño: una dotación tiene exactamente un destino, puesto o sala; conserva su periodo. |
| C16 | Solicitudes de reserva | ReservationRequests | Id; (EmployeeId, Day) activa; (DeskId, Day) asignada activa; Id → EmployeeId, ZoneId, DeskId?, Day, Status, CreatedUtc, AssignedUtc?, ExpiresUtc?, Revision | Índices parciales conservan historial. La espera no ocupa puesto; la zona del puesto coincide con la solicitud. |
| C17 | Series recurrentes | RecurringSeries / SeriesDays | Id; Id → EmployeeId, ZoneId, StartDate, EndDate, IsActive; (SeriesId, Weekday) → pertenencia | Diseño: días en relación auxiliar; las reservas generadas referencian su serie. |
| C18 | Políticas de reserva | ReservationPolicies | Id; (OrganizationId, Code); Id → OrganizationId, Code, Name, LeadDays, IsActive | Diseño: la asociación a sedes o zonas se resuelve por relación, sin duplicar la política. |
| C19 | Jornadas | Workdays | Id; (SiteId, Day); Id → SiteId, Day, StartMinutes, EndMinutes, IsActive | Diseño: jornada identificada por sede y fecha. |
| C20 | Convocatorias | Invitations | Id; Id → WorkdayId, TeamId, Title, CreatedByUserId, IsActive | Diseño: vincula jornada y equipo. |
| C21 | Participaciones | Participations | Id; (InvitationId, EmployeeId); Id → InvitationId, EmployeeId, AttendanceStatus | Diseño: participación individual, sin lista de asistentes en la convocatoria. |
| C22 | Reglas de asignación | AssignmentRules | Id; (OrganizationId, Code); Id → OrganizationId, Code, Priority, Criterion, IsActive | Diseño: criterio y prioridad; el prototipo aplicará el orden aprobado, sin editor de reglas. |
| C23 | Plantillas de avisos | NoticeTemplates | Id; (OrganizationId, Code); Id → OrganizationId, Code, Kind, Subject, Body, IsActive | Diseño: texto de plantilla atómico; no sustituye a los avisos ya emitidos. |
| C24 | Usuarios | AspNetUsers | Id; NormalizedUserName; Id → UserName, NormalizedUserName, DisplayName, Email, PasswordHash, SecurityStamp, LastAccessUtc, ... | Identity conserva credenciales; los datos laborales están en Employees. No se programa mantenimiento de usuarios. |
| C25 | Perfiles funcionales | AspNetRoles / privilegios funcionales de diseño | Id; NormalizedName; Id → Name, NormalizedName, ConcurrencyStamp; (RoleId, ResourceId) → Permissions | Identity precarga Empleado y Administrador; las relaciones de permisos configurables pertenecen al diseño completo. |

El código de empleado se canoniza al guardar y se conserva en una sola columna, sin dependencias entre dos representaciones del identificador. Los eventos y avisos tienen identificador propio y referencias a su solicitud; no se borran en cascada.

## Restricciones verificadas y límites

Se verifican organización activa única, códigos de empleado normalizados, una solicitud activa por persona y fecha, una asignación activa por puesto y fecha, espera sin puesto y pertenencia del puesto a la zona solicitada. Una versión numérica detecta modificaciones concurrentes en los catálogos preparados.

En el avance posterior del 2/12, los dos servicios programados validan organización y departamento activos, código único, versiones y bajas con relaciones activas. Se comprueban formularios, autorización y restablecimiento explícito. Los otros mantenimientos de diseño y las transiciones de reserva conservan su trabajo pendiente. [Guía del avance](iteraciones/catalogos-02.md).

[Fuente estructurada del modelo](../soporte/diseno/modelo-datos.json) · [Planificación vigente](iteraciones/iteracion-02.md).

## Referencias técnicas

- [Limitaciones del proveedor SQLite y uso de fechas UTC](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/limitations).
- [Índices y unicidad en Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/modeling/indexes).
- [Generación y conservación de migraciones](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing).

## Actualización del 11/12

El catálogo de equipos ya incorpora operaciones, autorización, código canonizado, control de versión y baja con dependencias. Sus pertenencias solo se consultan. La carga inicial o el restablecimiento explícito preparan cuatro zonas y dieciséis puestos; el arranque conserva las bases anteriores. No se modifica el esquema ni se requiere una migración nueva. [Incremento de equipos](iteraciones/equipos-03.md).
