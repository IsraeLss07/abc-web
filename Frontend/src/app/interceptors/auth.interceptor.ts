import { HttpInterceptorFn } from '@angular/common/http';

/**
 * Interceptor que asegura que todas las peticiones HTTP incluyan credenciales (cookies)
 * Necesario para que las cookies HTTP-Only se envíen en cada request
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  // Clonar la petición y agregar withCredentials: true
  // Esto es necesario para que el navegador envíe las cookies HTTP-Only
  const cloned = req.clone({
    withCredentials: true
  });
  
  return next(cloned);
};
