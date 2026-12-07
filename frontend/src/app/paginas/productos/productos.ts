import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { ServicioSesion } from '../../nucleo/servicios/servicio-sesion';

@Component({
  selector: 'app-productos',
  templateUrl: './productos.html',
  styleUrl: './productos.css',
})
export class Productos {
  private readonly servicioSesion = inject(ServicioSesion);
  private readonly enrutador = inject(Router);

  readonly usuario = this.servicioSesion.usuario;

  cerrarSesion(): void {
    this.servicioSesion.cerrarSesion().subscribe({
      next: () => void this.enrutador.navigate(['/iniciar-sesion']),
      error: () => void this.enrutador.navigate(['/iniciar-sesion']),
    });
  }
}
