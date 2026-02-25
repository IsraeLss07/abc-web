import { Component, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { LoginRequest } from '../../models/auth.model';
import { finalize } from 'rxjs/operators';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  credentials: LoginRequest = {
    username: '',
    password: ''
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
    if (!this.credentials.username || !this.credentials.password) {
      this.errorMessage = 'Por favor completa todos los campos';
      this.showModalError = true;
      this.cdr.detectChanges();
      return;
    }
    
    this.loading = true;
    this.errorMessage = '';
    this.showModalError = false;
    
    this.authService.login(this.credentials)
      .pipe(
        finalize(() => {
          this.loading = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: (response) => {
          if (response.exito) {
            // Login exitoso, redirigir al dashboard
            this.router.navigate(['/dashboard']);
          } else {
            this.errorMessage = response.mensaje || 'Usuario o contraseña incorrectos';
            this.showModalError = true;
            this.cdr.detectChanges();
          }
        },
        error: (error) => {
          this.errorMessage = error.mensaje || 'Error al iniciar sesión. Intenta de nuevo.';
          this.showModalError = true;
          this.cdr.detectChanges();
        }
      });
  }

  cerrarModalError(): void {
    this.showModalError = false;
    this.errorMessage = '';
  }
}
