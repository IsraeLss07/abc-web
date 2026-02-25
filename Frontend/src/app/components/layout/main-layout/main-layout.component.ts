import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { AuthService } from '../../../services/auth.service';
import { UsuarioDto } from '../../../models/auth.model';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatNativeDateModule } from '@angular/material/core';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [
    CommonModule, RouterModule, SidebarComponent,
    MatIconModule, MatButtonModule, MatListModule, MatTooltipModule, MatSidenavModule, MatNativeDateModule
  ],
  templateUrl: './main-layout.component.html',
  styleUrl: './main-layout.component.css'
})
export class MainLayoutComponent implements OnInit {
  usuario = {
    nombre: '',
    correo: '',
    iniciales: '',
    rol: ''
  };

  constructor(
    private authService: AuthService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    // Suscribirse a cambios en el usuario autenticado
    this.authService.user$.subscribe(user => {
      if (user) {
        // Usar el nombre completo del empleado si existe, sino el username
        this.usuario.nombre = user.empleado?.nombreCompleto || user.username || 'Usuario';
        this.usuario.correo = user.empleado?.dni || user.username;
        this.usuario.iniciales = this.getIniciales(user.empleado?.nombreCompleto || user.username || 'US');
        this.usuario.rol = user.rol || 'Usuario';
        // Forzar detección de cambios para que Angular actualice la vista
        this.cdr.detectChanges();
      }
      // No limpiar el usuario cuando es null para evitar que desaparezca durante la recarga de la página
      // El AuthService ya maneja el logout redirigiendo a /login
    });
  }

  private getIniciales(nombre: string): string {
    const palabras = nombre.trim().split(' ');
    if (palabras.length >= 2) {
      return (palabras[0][0] + palabras[1][ 0]).toUpperCase();
    }
    return nombre.substring(0, 2).toUpperCase();
  }
}
