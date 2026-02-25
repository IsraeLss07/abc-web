import { Component, Input } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatNativeDateModule } from '@angular/material/core';
import { ReloadService } from '../../../services/reload.service';
import { AuthService } from '../../../services/auth.service';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';

interface MenuItem {
  icon: string;
  label: string;
  route: string;
}

interface UserInfo {
  nombre: string;
  correo: string;  // DNI o username
  iniciales: string;
  rol: string;
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [
    CommonModule, RouterModule,
    MatIconModule, MatButtonModule, MatListModule, MatTooltipModule, MatSidenavModule, MatNativeDateModule
  ],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.css'
})
export class SidebarComponent {
  menuOpen = false;
  // Usuario actual mostrado en el sidebar
  @Input() usuario: UserInfo = {
    nombre: 'Usuario',
    correo: '',
    iniciales: 'US',
    rol: ''
  };

  menuItems: MenuItem[] = [
    { icon: 'dashboard', label: 'Panel Principal', route: '/dashboard' }
  ];
  toggleMenu() {
    this.menuOpen = !this.menuOpen;
  }

  closeMenu() {
    this.menuOpen = false;
  }

  constructor(
    private authService: AuthService,
    private reloadService: ReloadService,
    private router: Router
  ) {}

  logout(event: Event) {
    event.stopPropagation();
    // El logout ahora retorna un Observable que maneja la redirección
    this.authService.logout().subscribe();
  }

  onMenuItemClick(route?: string) {
    if (!route) return;
    const currentUrl = this.router.url.split('?')[0];
    if (currentUrl === route) {
      // Forzar reload si ya está en la ruta
      this.reloadService.triggerReload();
      // Forzar navegación para refrescar el componente
      this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
        this.router.navigateByUrl(route);
      });
    } else {
      this.router.navigateByUrl(route);
    }
    this.closeMenu();
  }
}
