import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { EmpleadosService, Empleado, EstadisticasDashboard, DepartamentoStats } from '../../services/empleados.service';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  nombreUsuario = 'Administrador';
  estadisticas: EstadisticasDashboard = {
    totalEmpleados: 0,
    empleadosActivos: 0,
    departamentos: 0,
    planillaMensual: 0,
    promedioEvaluacion: 0,
    totalEvaluaciones: 0
  };
  empleadosRecientes: Empleado[] = [];
  departamentosStats: DepartamentoStats[] = [];

  constructor(
    private authService: AuthService,
    private empleadosService: EmpleadosService,
    private cdr: ChangeDetectorRef
  ) {
    // Suscribirse a cambios en el usuario autenticado
    this.authService.user$.subscribe(user => {
      if (user) {
        this.nombreUsuario = user.empleado?.nombreCompleto || user.username || 'Administrador';
      }
    });
  }

  ngOnInit(): void {
    this.cargarDatos();
  }

  cargarDatos(): void {
    // Endpoints comentados - no existen en el backend
    // this.empleadosService.getEstadisticas().subscribe(stats => {
    //   this.estadisticas = stats;
    //   this.cdr.detectChanges();
    // });

    // this.empleadosService.getEmpleadosRecientes(4).subscribe(empleados => {
    //   this.empleadosRecientes = empleados;
    //   this.cdr.detectChanges();
    // });

    // this.empleadosService.getDepartamentosStats().subscribe(stats => {
    //   this.departamentosStats = stats;
    //   this.cdr.detectChanges();
    // });
  }

  getProgressWidth(cantidad: number): number {
    if (this.departamentosStats.length === 0) return 0;
    const max = Math.max(...this.departamentosStats.map(d => d.cantidad));
    return (cantidad / max) * 100;
  }

  obtenerIniciales(nombreCompleto: string): string {
    if (!nombreCompleto) return '??';
    const palabras = nombreCompleto.trim().split(' ');
    if (palabras.length >= 2) {
      return (palabras[0][0] + palabras[1][0]).toUpperCase();
    }
    return palabras[0].substring(0, 2).toUpperCase();
  }
}
