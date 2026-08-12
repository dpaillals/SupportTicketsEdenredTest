# Frontend Notes

La interfaz está implementada con Angular 20 y componentes standalone. Me fui por esta ruta porque encaja bien con una app de dominio pequeño/mediano y deja el código bastante directo de mantener sin meter más capas de las necesarias.

## Cómo corre

1. Instala dependencias en `frontend/`.
2. Ejecuta `npm start` o `npm run start`.
3. El frontend usa `proxy.conf.json` para enviar `/api` al backend en `http://localhost:5074`.

## Estructura relevante

- `src/app/features/tickets/pages/`
  - listado de tickets
  - vista de creación/edición reutilizable en modal
- `src/app/features/tickets/components/`
  - modal de detalle de solo lectura
  - modal reutilizable para crear y editar
- `src/app/features/tickets/services/`
  - `TicketsService` con HttpClient
- `src/app/features/tickets/models/`
  - contratos y enums del dominio UI

## Decisiones prácticas

- Usé formularios reactivos standalone porque la validación queda explícita y no depende de una estructura de módulo clásica.
- El listado consume el backend con paginación del lado del servidor para no cargar datos de más.
- El modal de detalle quedó en modo lectura para separar bien la consulta del flujo de edición.
- El modal reusable de crear/editar permite trabajar tickets y comentarios desde un único punto, que en la práctica es más cómodo para el usuario.

## Errores y UX

- Se muestran estados de carga para listado y detalle.
- Los formularios validan longitudes y campos requeridos.
- El comentario se maneja con tabla/listado y acciones directas para editar o eliminar.

## 3 mejoras futuras

1. Separar la tabla de comentarios en un componente reutilizable para reducir duplicación.
2. Agregar manejo centralizado de errores HTTP con interceptor y notificaciones más finas.
3. Implementar optimización visual tipo skeleton loading en lugar de spinners simples.
