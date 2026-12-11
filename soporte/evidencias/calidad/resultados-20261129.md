# Resultados de calidad de Nexo



Registro UTC: 2026-11-29T10:46:31.0440153+00:00

Acceso y persistencia técnica actuales; no se implementan funciones nuevas ni se cambian criterios del backlog.



| Capa | Casos correctos | Fallidos u omitidos |

|---|---:|---:|

| unitarias | 45 | 0 |

| integracion | 27 | 0 |

| aceptacion | 6 | 0 |



Cobertura combinada: 93.12 % de líneas y 88.98 % de ramas.

Configuración del arranque y formato horario: 100 % de líneas y ramas en las dos reglas aisladas. La cobertura global no mide el porcentaje del proyecto académico completado.



| Perfil de mutación | Detectados / válidos | Puntuación |

|---|---:|---:|

| Reglas | 29 / 30 | 96.67 % |

| Acceso | 27 / 28 | 96.43 % |



Se superan los siete controles del agregador y las 12 comprobaciones del paquete publicado.

Los supervivientes se conservan en la puntuación, con su revisión; no se han añadido exclusiones ni rebajado el umbral.



- src/Nexo.Web/Infrastructure/OfficeTime.cs:9 — Cultura invariante y es-ES producen el mismo formato numérico con el patrón actual; equivalencia revisada.

- src/Nexo.Web/Pages/Acceso/Entrar.cshtml.cs:30 — Cambiar la clave del error no altera el mensaje mostrado por el resumen All ni se consulta después; equivalencia revisada en el contexto actual.



[Guía, comandos, exclusiones y procedimiento](README.md).

[Registro estructurado y huellas](resultados-20261129.json).



Los informes históricos I01.1 y las entregas aprobadas permanecen intactos. Distingo estos resultados automatizados de mi recorrido de uso y de los criterios de aceptación.

