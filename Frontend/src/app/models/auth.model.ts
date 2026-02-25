// Interfaces para autenticación

// Request para login
export interface LoginRequest {
  username: string;
  password: string;
}

// Request para registro
export interface RegistroRequest {
  username: string;
  password: string;
  confirmPassword: string;
  email: string;
  dni: string;
}

// Datos del empleado
export interface EmpleadoDto {
  id: number;
  nombreCompleto: string;
  dni: string;
  departamento: string;
  cargo: string;
}

// Datos del usuario (respuesta de /me)
export interface UsuarioDto {
  id: number;
  username: string;
  rol: string;
  empleado: EmpleadoDto | null;
}

// Respuesta del backend para registro
export interface AuthResponse {
  exito: boolean;
  mensaje: string;
}

// Respuesta del endpoint /check
export interface CheckAuthResponse {
  isAuthenticated: boolean;
}
