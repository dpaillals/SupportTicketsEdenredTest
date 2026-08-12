import { HttpErrorResponse, HttpInterceptorFn } from "@angular/common/http";
import { inject } from "@angular/core";
import { catchError, throwError } from "rxjs";
import { NotifyService } from "../../shared/services/notify.service";

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const notify = inject(NotifyService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 400) {
        notify.show("error", "Solicitud inválida. Revisa los datos del formulario.");
      } else if (error.status === 404) {
        notify.show("error", "Recurso no encontrado.");
      } else if (error.status === 409) {
        notify.show("error", "Conflicto de negocio. Revisa el estado del ticket.");
      } else if (error.status >= 500) {
        notify.show("error", "Error del servidor. Intenta nuevamente.");
      } else {
        notify.show("error", "No fue posible completar la operación.");
      }

      return throwError(() => error);
    })
  );
};
