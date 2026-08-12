# Caso de Análisis - Gestión de Incidencias

Voy a plantearlo como lo haría en una entrevista técnica: con foco en valor de negocio, decisiones concretas y sin inflar la arquitectura de forma innecesaria.

## A) Requerimientos

### Funcionales

- Los operadores deben poder crear incidencias cuando una entrega falla.
- Los supervisores deben poder cambiar estados y revisar el historial de comentarios.
- El sistema debe permitir consultar incidencias por estado, prioridad y texto libre.
- Cada incidencia debe tener trazabilidad de quién la creó y quién añadió comentarios.
- La API debe servir tanto al frontend web como a terceros.

### No funcionales

- Autenticación y autorización por rol desde el inicio.
- Validación de datos en entrada.
- Buen nivel de observabilidad: logs, métricas y trazas.
- Capacidad para absorber picos de 10.000 incidencias por día.
- Diseño preparado para evolución sin romper contratos.

### Supuestos y preguntas abiertas

- ¿La identidad de usuario viene de un IdP corporativo o se manejará localmente al inicio?
- ¿Los terceros consumirán la misma API o habrá una capa separada?
- ¿La auditoría debe guardar solo cambios de estado o todo cambio relevante?
- ¿Se permite reasignar responsables o eso queda fuera de alcance inicial?
- ¿El portal legado expone servicios, base de datos o solo pantallas?

## B) Propuesta técnica

### Arquitectura

- API .NET expuesta al frontend y a terceros.
- Capa Application para casos de uso.
- Capa Domain para reglas y entidades.
- Capa Infrastructure para persistencia y adaptadores.

### Persistencia y auditoría

- EF Core para el núcleo transaccional porque me permite avanzar rápido y mantener el modelo legible.
- Auditoría por entidad con tabla de eventos o historial de cambios de estado.
- Si el volumen crece mucho, movería la auditoría a un esquema separado o a un almacén orientado a eventos.

### Integración con legado

- Primero intentaría integración por API o lectura controlada.
- Si el legado no coopera, usaría una capa de integración tipo batch o job programado.
- Para desacoplar picos, agregaría cola para notificaciones o sincronizaciones que no sean críticas en línea.

### Errores y observabilidad

- Middleware global de errores con respuesta homogénea.
- Logs estructurados con correlación por request.
- Métricas mínimas de throughput, errores y latencia.
- Trazas útiles para seguir una incidencia de punta a punta.

## C) ADR mini

### ADR 1 - EF Core vs Dapper

**Contexto:** necesito productividad sin perder control sobre el modelo de dominio.

**Decisión:** usar EF Core para el caso principal.

**Consecuencia:** gano velocidad, migraciones y mantenibilidad; si aparece una consulta crítica muy pesada, la optimizo puntualmente con SQL/DAO específico.

### ADR 2 - Monolito modular vs microservicios

**Contexto:** el equipo trabaja con releases quincenales y hay presión por entregar valor pronto.

**Decisión:** empezar con monolito modular bien separado por capas.

**Consecuencia:** reduzco complejidad operativa y acelero la entrega; si el negocio lo justifica, luego puedo extraer módulos con menos fricción.

## D) Sprint plan

### Historias de usuario

1. Como operador quiero crear incidencias para registrar fallas de entrega.
2. Como supervisor quiero cambiar el estado de una incidencia para reflejar su avance.
3. Como operador quiero comentar incidencias para aportar contexto operativo.
4. Como supervisor quiero ver el detalle completo para decidir acciones.
5. Como usuario autenticado quiero filtrar incidencias por prioridad y estado para encontrar rápido una incidencia.
6. Como equipo técnico quiero auditar cambios de estado para tener trazabilidad.
7. Como tercero quiero consumir la API para integrar un sistema externo.
8. Como administrador quiero ver métricas básicas para detectar saturación.

### Criterios de aceptación de 2 historias

**Historia 1: crear incidencias**
- Se puede registrar una incidencia con título, descripción y prioridad.
- El sistema rechaza títulos vacíos o demasiado cortos.
- La incidencia queda disponible inmediatamente en el listado.

**Historia 2: cambiar estado**
- Solo se permiten estados válidos.
- El cambio queda auditado.
- La API responde con error claro si la transición no es válida.

### Estimación relativa

- Crear incidencias: M
- Cambiar estado: S
- Comentarios: M
- Detalle: S
- Filtros y paginación: M
- Auditoría: L
- Integración con terceros: L
- Métricas básicas: M

### Riesgos

- Integración con el legado más lenta de lo esperado.
- Crecimiento rápido de consultas si no se indexa bien.
- Ambigüedad en reglas de negocio de auditoría y estados.
