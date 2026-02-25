import { Component, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { RegistroRequest } from '../../models/auth.model';
import { finalize } from 'rxjs/operators';

@Component({
  selector: 'app-registro',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './registro.component.html',
  styleUrl: './registro.component.css'
})
export class RegistroComponent {
  formData: RegistroRequest = {
    username: '',
    password: '',
    confirmPassword: '',
    email: '',
    dni: ''
  };

  loading = false;
  errorMessage = '';
  showModalError = false;

  constructor(
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  onSubmit(): void {
    if (!this.validarFormulario()) {
      this.showModalError = true;
      this.cdr.detectChanges();
      return;
    }
    
    this.loading = true;
    this.errorMessage = '';
    this.showModalError = false;
    
    const request: RegistroRequest = {
      username: this.formData.username.trim(),
      password: this.formData.password,
      confirmPassword: this.formData.confirmPassword,
      email: this.formData.email.trim(),
      dni: this.formData.dni.trim()
    };
    
    this.authService.registro(request)
      .pipe(
        finalize(() => {
          this.loading = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: (response) => {
          if (response.exito) {
            // Redirigir directamente al login
            this.router.navigate(['/login']);
          } else {
            this.errorMessage = response.mensaje || 'Error al crear la cuenta.';
            this.showModalError = true;
            this.cdr.detectChanges();
          }
        },
        error: (error) => {
          this.errorMessage = error.error?.mensaje || error.mensaje || 'Error al crear la cuenta. Por favor verifica los datos e intenta de nuevo.';
          this.showModalError = true;
          this.cdr.detectChanges();
        }
      });
  }

  private validarFormulario(): boolean {
    // Validar campos requeridos
    if (!this.formData.dni || !this.formData.username || 
        !this.formData.email || !this.formData.password) {
      this.errorMessage = 'Por favor completa todos los campos';
      return false;
    }

    // Validar DNI (8 dígitos)
    const dniRegex = /^[0-9]{8}$/;
    if (!dniRegex.test(this.formData.dni)) {
      this.errorMessage = 'El DNI debe tener 8 dígitos';
      return false;
    }

    // Validar nombre de usuario (solo letras, números y guión bajo)
    const usernameRegex = /^[a-zA-Z0-9_]+$/;
    if (!usernameRegex.test(this.formData.username)) {
      this.errorMessage = 'El nombre de usuario solo puede contener letras, números y guión bajo';
      return false;
    }

    if (this.formData.username.length < 3) {
      this.errorMessage = 'El nombre de usuario debe tener al menos 3 caracteres';
      return false;
    }

    // Validar formato de email
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(this.formData.email)) {
      this.errorMessage = 'Por favor ingresa un correo electrónico válido';
      return false;
    }

    // Validar longitud de contraseña
    if (this.formData.password.length < 6) {
      this.errorMessage = 'La contraseña debe tener al menos 6 caracteres';
      return false;
    }

    // Validar que las contraseñas coincidan
    if (this.formData.password !== this.formData.confirmPassword) {
      this.errorMessage = 'Las contraseñas no coinciden';
      return false;
    }

    return true;
  }

  cerrarModalError(): void {
    this.showModalError = false;
    this.errorMessage = '';
  }
}