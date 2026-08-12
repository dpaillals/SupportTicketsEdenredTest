# Backend Decisions

- Arquitectura en capas (API, Application, Domain, Infrastructure) para separar responsabilidades y facilitar pruebas/mantenimiento.
- DTOs en entrada/salida para evitar overposting y desacoplar contrato HTTP del modelo de dominio.
- Validación con FluentValidation por claridad declarativa y mensajes uniformes de errores en payload.
- Middleware global de excepciones para mapear reglas de negocio a códigos HTTP consistentes (400, 404, 409, 500).
- Estados de ticket modelados como enum y transición validada en servicio para centralizar reglas del negocio.
- Header X-User como stub de identidad para dejar el sistema preparado para autenticación real futura (JWT/OIDC).
- Persistencia con EF Core y repositorios para encapsular acceso a datos y mantener limpia la capa de aplicación.
- Búsqueda, filtros y paginación resueltos en consulta de repositorio para eficiencia y experiencia de API en listados.
- Trade-off: se priorizó simplicidad de entrega sobre observabilidad avanzada (tracing distribuido, métricas detalladas).
- Trade-off: no se implementaron pruebas automatizadas en esta fase; siguiente mejora recomendada es cubrir servicios críticos con xUnit.
