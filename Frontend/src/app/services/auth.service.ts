import { Injectable, Inject, PLATFORM_ID } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { isPlatformBrowser } from '@angular/common';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, catchError, map, throwError, take, tap, switchMap, of, shareReplay, filter, first, delay, timeout } from 'rxjs';
import { LoginRequest, RegistroRequest, AuthResponse, UsuarioDto, CheckAuthResponse } from '../models/auth.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly apiUrl = '/api/auth';
  
  // Estado del usuario actual
  private userSubject = new BehaviorSubject<UsuarioDto | null>(null);
  public user$ = this.userSubject.asObservable();
  
  // Flag para saber si la verificación inicial ya terminó (exitosa o fallida)
  private authCheckSubject = new BehaviorSubject<boolean>(false);
  public authCheckComplete$ = this.authCheckSubject.asObservable();

  constructor(
    private http: HttpClient,
    private router: Router,
    @Inject(PLATFORM_ID) private platformId: Object
  ) {
    // Verificar autenticación al iniciar el servicio solo en el navegador
    if (isPlatformBrowser(this.platformId)) {
      this.initializeAuth();
    }
  }

  /**
   * Inicializa la autenticación verificando con el backend
   */
  private initializeAuth(): void {
    this.checkAuth().pipe(take(1)).subscribe({
      next: (response) => {
        if (response.isAuthenticated) {
          this.loadCurrentUser();
        } else {
          this.authCheckSubject.next(true);
        }
      },
      error: () => {
        this.userSubject.next(null);
        this.authCheckSubject.next(true);
      }
    });
  }

  /**
   * GET /check - Verifica si hay una sesión activa
   */
  checkAuth(): Observable<CheckAuthResponse> {
    return this.http.get<CheckAuthResponse>(`${this.apiUrl}/check`, {
      withCredentials: true
    }).pipe(
      catchError(() => {
        return throwError(() => ({ isAuthenticated: false }));
      })
    );
  }

  /**
   * Espera a que termine la verificación inicial, pero nunca más de 5 segundos
   */
  waitForAuthCheck(): Observable<boolean> {
    // Si ya se completó la verificación, retornar el estado actual
    if (this.authCheckSubject.value) {
      return of(this.userSubject.value !== null);
    }
    // Esperar a que se complete la verificación inicial, pero con timeout de 5s
    return this.authCheckComplete$.pipe(
      filter(complete => complete === true),
      first(),
      timeout(5000),
      map(() => this.userSubject.value !== null),
      catchError(() => of(false)) // Si hay timeout, asumir no autenticado
    );
  }

  /**
   * Carga los datos del usuario actual desde el endpoint /me
   */
  private loadCurrentUser(): void {
    this.getCurrentUser().pipe(take(1)).subscribe({
      next: (user) => {
        this.userSubject.next(user);
        this.authCheckSubject.next(true);
      },
      error: () => {
        this.userSubject.next(null);
        this.authCheckSubject.next(true);
      }
    });
  }

  /**
   * GET /me - Obtiene los datos del usuario autenticado
   */
  getCurrentUser(): Observable<UsuarioDto> {
    return this.http.get<UsuarioDto>(`${this.apiUrl}/me`, {
      withCredentials: true
    });
  }

  /**
   * POST /register - Registra un nuevo usuario
   */
  registro(request: RegistroRequest): Observable<AuthResponse> {
    return this.http.post<any>(`${this.apiUrl}/register`, request, {
      headers: { 'Content-Type': 'application/json' },
      withCredentials: true
    }).pipe(
      take(1),
      map(response => ({
        exito: true,
        mensaje: response?.message || response?.msg || 'Usuario registrado exitosamente'
      })),
      catchError((error: HttpErrorResponse) => {
        let errorMsg = 'Error al registrar usuario';
        
        if (error.status === 0) {
          errorMsg = 'No se puede conectar al servidor. Verifica que el backend esté corriendo.';
        } else if (error.status === 500) {
          errorMsg = error.error?.message || error.error?.error || 'Error interno del servidor';
        } else if (error.status === 400) {
          errorMsg = error.error?.message || error.error?.error || 'Datos inválidos';
        } else {
          errorMsg = error.error?.message || error.error?.error || errorMsg;
        }
        
        return throwError(() => ({ exito: false, mensaje: errorMsg }));
      })
    );
  }

  /**POST /login - Inicia sesión con username y password
   */
  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http.post<any>(`${this.apiUrl}/login`, request, {
      headers: { 'Content-Type': 'application/json' },
      withCredentials: true
    }).pipe(
      take(1),
      map((response) => {
        // Después del login exitoso, cargar los datos del usuario de forma asíncrona
        this.loadCurrentUser();
        return {
          exito: true,
          mensaje: 'Login exitoso'
        };
      }),
      catchError((error: HttpErrorResponse) => {
        let errorMsg = 'Error al iniciar sesión';
        
        if (error.status === 0) {
          errorMsg = 'No se puede conectar al servidor. Verifica que el backend esté corriendo.';
        } else if (error.status === 401) {
          errorMsg = error.error?.message || error.error?.error || 'Usuario o contraseña incorrectos';
        } else if (error.status === 400) {
          errorMsg = error.error?.message || error.error?.error || 'Datos inválidos';
        } else if (error.status === 500) {
          errorMsg = error.error?.message || error.error?.error || 'Error interno del servidor';
        } else {
          errorMsg = error.error?.message || error.error?.error || errorMsg;
        }
        
        return throwError(() => ({ exito: false, mensaje: errorMsg }));
      })
    );
  }

  /**
   * POST /logout - Cierra la sesión y borra la cookie
   */
  logout(): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/logout`, {}, {
      withCredentials: true
    }).pipe(
      tap(() => {
        this.userSubject.next(null);
        this.authCheckSubject.next(true);
        this.router.navigate(['/login']);
      }),
      catchError((error: HttpErrorResponse) => {
        // Incluso si hay error, limpiar el estado local
        this.userSubject.next(null);
        this.authCheckSubject.next(true);
        this.router.navigate(['/login']);
        return throwError(() => error);
      })
    );
  }

  /**
   * Verifica si el usuario está autenticado (sincrónico)
   */
  isAuthenticated(): boolean {
    return this.userSubject.value !== null;
  }

  /**
   * Obtiene el usuario actual (sincrónico)
   */
  getCurrentUserSync(): UsuarioDto | null {
    return this.userSubject.value;
  }

  /**
   * Verifica si el usuario tiene un rol específico
   */
  hasRole(rol: string): boolean {
    const user = this.userSubject.value;
    return user?.rol === rol;
  }

  /**
   * Verifica autenticación en backend y carga usuario si corresponde (para el guard)
   */
  verifyAuthOnDemand(): Observable<boolean> {
    return this.checkAuth().pipe(
      switchMap(response => {
        if (response.isAuthenticated) {
          return this.getCurrentUser().pipe(
            map(user => {
              this.userSubject.next(user);
              return true;
            }),
            catchError(() => {
              this.userSubject.next(null);
              return of(false);
            })
          );
        } else {
          this.userSubject.next(null);
          return of(false);
        }
      }),
      catchError(() => {
        this.userSubject.next(null);
        return of(false);
      })
    );
  }
}
