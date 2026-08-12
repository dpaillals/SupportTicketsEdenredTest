import { HttpInterceptorFn } from "@angular/common/http";
import { environment } from "../../../environments/environment";

export const userTraceInterceptor: HttpInterceptorFn = (req, next) => {
  const cloned = req.clone({
    setHeaders: {
      "X-User": environment.defaultUser
    }
  });

  return next(cloned);
};
