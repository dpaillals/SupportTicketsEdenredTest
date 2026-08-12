# SupportTickets - Entrega Técnica Fullstack

Este repositorio contiene la solución del examen técnico con enfoque principal en backend .NET para gestión de tickets de soporte.

## Estructura

- backend/: API REST en .NET 8 (arquitectura en capas)
- frontend/: Angular 20 standalone con modales reutilizables
- db/: scripts SQL, consultas y notas de performance
- docs/: decisiones técnicas, frontend notes y caso de análisis

## Backend

Ruta de la solución:

- backend/SupportTickets/SupportTickets.slnx

### Arranque rápido con PowerShell

Si quieres levantar todo sin recordar comandos sueltos, usa los scripts que ya dejé preparados:

```powershell
cd backend/SupportTickets
.\start-backend.ps1
```

Ese script restaura, compila y levanta la API con Swagger.

Para el frontend:

```powershell
cd frontend
.\start-frontend.ps1
```

Ese script instala dependencias si hace falta y arranca Angular con el proxy configurado.

### Tecnologías

- .NET 8
- ASP.NET Core Web API
- EF Core
- FluentValidation
- Swagger (OpenAPI)
- Angular 20
- Bootstrap 5

### Requisitos

- .NET SDK 8+
- SQL Server local o remoto

### Configuración

1. Actualiza la cadena de conexión en:
   - backend/SupportTickets/SupportTickets.API/appsettings.Development.json
2. Verifica que la base de datos sea accesible.
3. Si vas a usar el flujo de desarrollo, recuerda que el backend se levanta con `start-backend.ps1` y el frontend con `start-frontend.ps1`.

### Ejecutar backend

Desde la raíz del repo:

```powershell
cd backend/SupportTickets
dotnet restore
dotnet build
dotnet run --project SupportTickets.API/SupportTickets.API.csproj --launch-profile https
```

Swagger:

- https://localhost:7017/swagger
- http://localhost:5074/swagger

## Endpoints principales

### Tickets

- GET /api/tickets?status=&priority=&q=&page=&pageSize=
- GET /api/tickets/{id}
- POST /api/tickets
- PUT /api/tickets/{id}
- DELETE /api/tickets/{id}

### Comentarios

- GET /api/tickets/{id}/comments
- POST /api/tickets/{id}/comments

## Ejemplos de request

### Crear ticket

```http
POST /api/tickets
Content-Type: application/json
X-User: qa@local

{
  "title": "Error en login corporativo",
  "description": "Usuarios reportan falla intermitente al autenticar.",
  "priority": "High"
}
```

### Cambiar estado

El flujo visible quedó centrado en creación, edición, comentarios y eliminación total del ticket desde confirmación SweetAlert2.

### Crear comentario

```http
POST /api/tickets/{id}/comments
Content-Type: application/json
X-User: supervisor@local

{
  "text": "Se escala a infraestructura para revisión de red."
}
```

## Manejo de errores

La API responde de forma consistente mediante middleware global:

- 400: errores de validación
- 404: recurso no encontrado
- 409: conflicto de negocio
- 500: error inesperado

## Evidencia funcional rápida

Pruebas de smoke ejecutadas en endpoints críticos:

- GET list tickets: OK
- GET detalle inexistente: 404 esperado
- POST/PUT/PATCH tickets: OK con validaciones
- GET/POST comments: OK con validaciones y 404 esperado en ticket inexistente

## Entregables backend cubiertos

- Código backend en capas
- README con requisitos, ejecución y endpoints
- Documento de decisiones: docs/backend-decisions.md

## Entregables adicionales ya incluidos

- Base de datos: db/supporttickets.sql
- Frontend notes: docs/frontend-notes.md
- Caso de análisis: docs/caso-analisis.md

## Entregable opcional pendiente

- Colección Postman/Thunder Client (puede agregarse para sumar puntos)
