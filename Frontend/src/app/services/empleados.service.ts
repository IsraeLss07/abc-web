import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Departamento {
  id: number;
  nombre: string;
  descripcion: string;
}

export interface Cargo {
  id: number;
  nombre: string;
  descripcion: string;
}

export interface Afp {
  id: number;
  nombre: string;
  porcentajeAporte: number;
}

export interface Empleado {
  id: number;
  dni: string;
  nombres: string;
  apellidos: string;
  nombreCompleto: string;
  nombreDepartamento: string;
  nombreCargo: string;
  nombreAFP: string;
  sueldo: number;
  estado: boolean;
}

export interface EmpleadosPaginadosResponse {
  items: Empleado[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface NuevoEmpleadoRequest {
  dni: string;
  nombres: string;
  apellidos: string;
  fechaNacimiento: string;
  fechaIngreso: string;
  sueldo: number;
  nombreDepartamento: string;
  nombreCargo: string;
  nombreAFP: string;
}

export interface DepartamentoStats {
  nombre: string;
  cantidad: number;
}

export interface EstadisticasDashboard {
  totalEmpleados: number;
  empleadosActivos: number;
  departamentos: number;
  planillaMensual: number;
  promedioEvaluacion: number;
  totalEvaluaciones: number;
}

@Injectable({
  providedIn: 'root'
})
export class EmpleadosService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5056/api';

  constructor() {}

  getEstadisticas(): Observable<EstadisticasDashboard> {
    return this.http.get<EstadisticasDashboard>(`${this.apiUrl}/empleados/estadisticas`);
  }

  getEmpleadosRecientes(cantidad: number = 4): Observable<Empleado[]> {
    return this.http.get<Empleado[]>(`${this.apiUrl}/empleados/recientes?cantidad=${cantidad}`);
  }

  getDepartamentosStats(): Observable<DepartamentoStats[]> {
    return this.http.get<DepartamentoStats[]>(`${this.apiUrl}/empleados/departamentos-stats`);
  }

  getTodosEmpleados(pageNumber: number = 1, pageSize: number = 10): Observable<EmpleadosPaginadosResponse> {
    return this.http.get<EmpleadosPaginadosResponse>(`${this.apiUrl}/empleados?pageNumber=${pageNumber}&pageSize=${pageSize}`);
  }

  getDepartamentos(): Observable<Departamento[]> {
    return this.http.get<Departamento[]>(`${this.apiUrl}/catalogs/departamentos`);
  }

  getCargos(): Observable<Cargo[]> {
    return this.http.get<Cargo[]>(`${this.apiUrl}/catalogs/cargos`);
  }

  getAfps(): Observable<Afp[]> {
    return this.http.get<Afp[]>(`${this.apiUrl}/catalogs/afps`);
  }

  crearEmpleado(request: NuevoEmpleadoRequest): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/empleados`, request);
  }

  actualizarEmpleado(id: number, request: Partial<NuevoEmpleadoRequest>): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/empleados/${id}`, request);
  }

  eliminarEmpleado(id: number): Observable<{message: string}> {
    return this.http.delete<{message: string}>(`${this.apiUrl}/empleados/${id}`);
  }
}
