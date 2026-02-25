import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EmpleadosService, Empleado, EstadisticasDashboard, NuevoEmpleadoRequest, Departamento, Cargo, Afp } from '../../services/empleados.service';
import { AuthService } from '../../services/auth.service';
import { finalize } from 'rxjs/operators';

@Component({
  selector: 'app-empleados',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './empleados.component.html',
  styleUrl: './empleados.component.css'
})
export class EmpleadosComponent implements OnInit {
  rolUsuario: string = 'Usuario';
  empleados: Empleado[] = [];
  empleadosFiltrados: Empleado[] = [];
  estadisticas: EstadisticasDashboard = {
    totalEmpleados: 0,
    empleadosActivos: 0,
    departamentos: 0,
    planillaMensual: 0,
    promedioEvaluacion: 0,
    totalEvaluaciones: 0
  };
  
  busqueda: string = '';
  filtroDepartamento: string = 'Todos';
  filtroEstado: string = 'Todos';
  
  departamentos: Departamento[] = [];
  cargos: Cargo[] = [];
  afps: Afp[] = [];

  // Paginación
  pageNumber: number = 1;
  pageSize: number = 10;
  totalCount: number = 0;
  totalPages: number = 0;
  hasPreviousPage: boolean = false;
  hasNextPage: boolean = false;

  // Modal Nuevo Empleado
  showModal: boolean = false;
  guardando: boolean = false;
  errorModal: string = '';

  // Modal Editar Empleado
  showModalEditar: boolean = false;
  editando: boolean = false;
  errorModalEditar: string = '';
  empleadoEditando: Empleado | null = null;

  // Modal Detalle Empleado
  showModalDetalle: boolean = false;
  empleadoSeleccionado: Empleado | null = null;

  // Modal Éxito
  showModalExito: boolean = false;

  // Modal Eliminación
  showModalEliminarExito: boolean = false;
  showModalEliminarError: boolean = false;
  mensajeEliminacion: string = '';
  eliminando: boolean = false;

  // Modal Actualización
  showModalActualizarExito: boolean = false;
  showModalActualizarError: boolean = false;
  mensajeActualizacion: string = '';

  // Formulario
  nuevoEmpleado: NuevoEmpleadoRequest = {
    dni: '',
    nombres: '',
    apellidos: '',
    fechaNacimiento: '',
    fechaIngreso: '',
    sueldo: 0,
    nombreDepartamento: '',
    nombreCargo: '',
    nombreAFP: ''
  };

  // Formulario Editar
  empleadoEditar: any = {
    id: 0,
    dni: '',
    nombres: '',
    apellidos: '',
    fechaNacimiento: '',
    fechaIngreso: '',
    sueldo: 0,
    nombreDepartamento: '',
    nombreCargo: '',
    nombreAFP: ''
  };

  constructor(
    private empleadosService: EmpleadosService,
    private authService: AuthService,
    private cdr: ChangeDetectorRef
  ) {
    // Suscribirse a cambios en el usuario autenticado
    this.authService.user$.subscribe(user => {
      if (user) {
        this.rolUsuario = user.rol || 'Usuario';
      }
    });
  }

  ngOnInit(): void {
    this.cargarDatos();
    this.cargarCatalogos();
  }

  cargarDatos(): void {
    // Endpoint de estadísticas comentado - no existe en el backend
    // this.empleadosService.getEstadisticas().subscribe(stats => {
    //   this.estadisticas = stats;
    //   this.cdr.detectChanges();
    // });

    this.empleadosService.getTodosEmpleados(this.pageNumber, this.pageSize).subscribe(response => {
      this.empleados = response.items;
      this.empleadosFiltrados = response.items;
      this.totalCount = response.totalCount;
      this.totalPages = response.totalPages;
      this.hasPreviousPage = response.hasPreviousPage;
      this.hasNextPage = response.hasNextPage;
      
      this.aplicarFiltros();
      this.cdr.detectChanges();
    });
  }

  cargarCatalogos(): void {
    this.empleadosService.getDepartamentos().subscribe(deps => {
      this.departamentos = deps;
    });

    this.empleadosService.getCargos().subscribe(cargos => {
      this.cargos = cargos;
    });

    this.empleadosService.getAfps().subscribe(afps => {
      this.afps = afps;
    });
  }

  aplicarFiltros(): void {
    let resultado = [...this.empleados];

    // Filtro por búsqueda
    if (this.busqueda.trim()) {
      const termino = this.busqueda.toLowerCase().trim();
      resultado = resultado.filter(emp => 
        emp.nombreCompleto.toLowerCase().includes(termino) ||
        emp.dni.includes(termino)
      );
    }

    // Filtro por departamento
    if (this.filtroDepartamento && this.filtroDepartamento !== 'Todos') {
      resultado = resultado.filter(emp => emp.nombreDepartamento === this.filtroDepartamento);
    }

    // Filtro por estado
    if (this.filtroEstado && this.filtroEstado !== 'Todos') {
      const estadoBuscado = this.filtroEstado === 'Activo';
      resultado = resultado.filter(emp => emp.estado === estadoBuscado);
    }

    this.empleadosFiltrados = resultado;
  }

  onBusquedaChange(): void {
    this.aplicarFiltros();
  }

  onFiltroDepartamentoChange(): void {
    this.aplicarFiltros();
  }

  onFiltroEstadoChange(): void {
    this.aplicarFiltros();
  }

  verEmpleado(empleado: Empleado): void {
    this.empleadoSeleccionado = empleado;
    this.showModalDetalle = true;
  }

  cerrarModalDetalle(): void {
    this.showModalDetalle = false;
    this.empleadoSeleccionado = null;
  }

  editarEmpleado(empleado: Empleado): void {
    this.empleadoEditando = empleado;
    this.empleadoEditar = {
      id: empleado.id,
      dni: empleado.dni,
      nombres: empleado.nombres,
      apellidos: empleado.apellidos,
      fechaNacimiento: '',
      fechaIngreso: '',
      sueldo: empleado.sueldo,
      nombreDepartamento: empleado.nombreDepartamento,
      nombreCargo: empleado.nombreCargo,
      nombreAFP: empleado.nombreAFP
    };
    this.showModalEditar = true;
  }

  eliminarEmpleado(empleado: Empleado): void {
    if (confirm(`¿Estás seguro de eliminar a ${empleado.nombreCompleto}?`)) {
      this.eliminando = true;
      this.mensajeEliminacion = '';

      this.empleadosService.eliminarEmpleado(empleado.id)
        .pipe(
          finalize(() => {
            this.eliminando = false;
            this.cdr.detectChanges();
          })
        )
        .subscribe({
          next: (response) => {
            console.log('Empleado eliminado:', response);
            this.mensajeEliminacion = response.message || 'Empleado eliminado exitosamente';
            this.showModalEliminarExito = true;
            this.cargarDatos();
          },
          error: (error) => {
            console.error('Error al eliminar empleado:', error);
            this.mensajeEliminacion = error.error?.message || 'Error al eliminar el empleado';
            this.showModalEliminarError = true;
          }
        });
    }
  }

  abrirModalNuevoEmpleado(): void {
    this.resetFormulario();
    this.showModal = true;
  }

  cerrarModal(): void {
    this.showModal = false;
    this.resetFormulario();
  }

  resetFormulario(): void {
    this.nuevoEmpleado = {
      dni: '',
      nombres: '',
      apellidos: '',
      fechaNacimiento: '',
      fechaIngreso: '',
      sueldo: 0,
      nombreDepartamento: '',
      nombreCargo: '',
      nombreAFP: ''
    };
    this.errorModal = '';
  }

  validarFormulario(): boolean {
    if (!this.nuevoEmpleado.dni || this.nuevoEmpleado.dni.length !== 8) {
      this.errorModal = 'El DNI debe tener 8 dígitos';
      return false;
    }

    if (!this.nuevoEmpleado.nombres.trim()) {
      this.errorModal = 'Ingrese los nombres';
      return false;
    }

    if (!this.nuevoEmpleado.apellidos.trim()) {
      this.errorModal = 'Ingrese los apellidos';
      return false;
    }

    if (!this.nuevoEmpleado.fechaNacimiento) {
      this.errorModal = 'Seleccione la fecha de nacimiento';
      return false;
    }

    if (!this.nuevoEmpleado.fechaIngreso) {
      this.errorModal = 'Seleccione la fecha de ingreso';
      return false;
    }

    if (!this.nuevoEmpleado.sueldo || this.nuevoEmpleado.sueldo <= 0) {
      this.errorModal = 'Ingrese un sueldo válido';
      return false;
    }

    if (!this.nuevoEmpleado.nombreDepartamento) {
      this.errorModal = 'Seleccione un departamento';
      return false;
    }

    if (!this.nuevoEmpleado.nombreCargo) {
      this.errorModal = 'Seleccione un cargo';
      return false;
    }

    if (!this.nuevoEmpleado.nombreAFP) {
      this.errorModal = 'Seleccione una AFP';
      return false;
    }

    return true;
  }

  registrarEmpleado(): void {
    if (!this.validarFormulario()) {
      return;
    }

    this.guardando = true;
    this.errorModal = '';

    console.log('Enviando empleado:', this.nuevoEmpleado);

    this.empleadosService.crearEmpleado(this.nuevoEmpleado)
      .pipe(
        finalize(() => {
          console.log('Finalizando request...');
          this.guardando = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: (response) => {
          console.log('Empleado creado exitosamente:', response);
          this.cerrarModal();
          this.cargarDatos();
          this.showModalExito = true;
          this.cdr.detectChanges();
        },
        error: (error) => {
          console.error('Error al crear empleado:', error);
          this.errorModal = error.error?.mensaje || error.message || 'Error al registrar el empleado';
          this.cdr.detectChanges();
        }
      });
  }

  cerrarModalExito(): void {
    this.showModalExito = false;
  }

  cerrarModalEliminarExito(): void {
    this.showModalEliminarExito = false;
    this.mensajeEliminacion = '';
  }

  cerrarModalEliminarError(): void {
    this.showModalEliminarError = false;
    this.mensajeEliminacion = '';
  }

  cerrarModalActualizarExito(): void {
    this.showModalActualizarExito = false;
    this.mensajeActualizacion = '';
  }

  cerrarModalActualizarError(): void {
    this.showModalActualizarError = false;
    this.mensajeActualizacion = '';
  }

  cerrarModalEditar(): void {
    this.showModalEditar = false;
    this.resetFormularioEditar();
  }

  resetFormularioEditar(): void {
    this.empleadoEditar = {
      id: 0,
      dni: '',
      nombres: '',
      apellidos: '',
      fechaNacimiento: '',
      fechaIngreso: '',
      sueldo: 0,
      nombreDepartamento: '',
      nombreCargo: '',
      nombreAFP: ''
    };
    this.empleadoEditando = null;
    this.errorModalEditar = '';
  }

  validarFormularioEditar(): boolean {
    if (!this.empleadoEditar.dni || this.empleadoEditar.dni.length !== 8) {
      this.errorModalEditar = 'El DNI debe tener 8 dígitos';
      return false;
    }

    if (!this.empleadoEditar.nombres.trim()) {
      this.errorModalEditar = 'Ingrese los nombres';
      return false;
    }

    if (!this.empleadoEditar.apellidos.trim()) {
      this.errorModalEditar = 'Ingrese los apellidos';
      return false;
    }

    if (!this.empleadoEditar.sueldo || this.empleadoEditar.sueldo <= 0) {
      this.errorModalEditar = 'Ingrese un sueldo válido';
      return false;
    }

    if (!this.empleadoEditar.nombreDepartamento) {
      this.errorModalEditar = 'Seleccione un departamento';
      return false;
    }

    if (!this.empleadoEditar.nombreCargo) {
      this.errorModalEditar = 'Seleccione un cargo';
      return false;
    }

    if (!this.empleadoEditar.nombreAFP) {
      this.errorModalEditar = 'Seleccione una AFP';
      return false;
    }

    return true;
  }

  actualizarEmpleado(): void {
    if (!this.validarFormularioEditar()) {
      return;
    }

    this.editando = true;
    this.errorModalEditar = '';
    this.mensajeActualizacion = '';

    // Preparar el payload con solo los campos necesarios
    const payload: any = {
      dni: this.empleadoEditar.dni,
      nombres: this.empleadoEditar.nombres,
      apellidos: this.empleadoEditar.apellidos,
      sueldo: this.empleadoEditar.sueldo,
      nombreDepartamento: this.empleadoEditar.nombreDepartamento,
      nombreCargo: this.empleadoEditar.nombreCargo,
      nombreAFP: this.empleadoEditar.nombreAFP
    };

    // Agregar fechas solo si existen
    if (this.empleadoEditar.fechaNacimiento) {
      payload.fechaNacimiento = this.empleadoEditar.fechaNacimiento;
    }
    if (this.empleadoEditar.fechaIngreso) {
      payload.fechaIngreso = this.empleadoEditar.fechaIngreso;
    }

    this.empleadosService.actualizarEmpleado(this.empleadoEditar.id, payload)
      .pipe(
        finalize(() => {
          this.editando = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: (response) => {
          console.log('Empleado actualizado:', response);
          this.mensajeActualizacion = 'Empleado actualizado exitosamente';
          this.showModalActualizarExito = true;
          this.cerrarModalEditar();
          this.cargarDatos();
        },
        error: (error) => {
          console.error('Error al actualizar empleado:', error);
          this.mensajeActualizacion = error.error?.message || error.error?.title || 'Error al actualizar el empleado';
          this.showModalActualizarError = true;
          this.cerrarModalEditar();
        }
      });
  }

  cambiarPagina(nuevaPagina: number): void {
    if (nuevaPagina >= 1 && nuevaPagina <= this.totalPages) {
      this.pageNumber = nuevaPagina;
      this.cargarDatos();
    }
  }

  obtenerIniciales(nombreCompleto: string): string {
    if (!nombreCompleto) return '??';
    const palabras = nombreCompleto.trim().split(' ');
    if (palabras.length >= 2) {
      return (palabras[0][0] + palabras[1][0]).toUpperCase();
    }
    return palabras[0].substring(0, 2).toUpperCase();
  }

  get empleadosInactivos(): number {
    return this.estadisticas.totalEmpleados - this.estadisticas.empleadosActivos;
  }
}
