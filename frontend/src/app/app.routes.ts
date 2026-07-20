import { Routes } from '@angular/router';

import { LoginComponent } from './auth/login/login.component';
import { sessionGuard } from './auth/session.guard';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  {
    path: '',
    canActivate: [sessionGuard],
    children: [
      // Cada historia de usuario agrega sus rutas hijas acá al implementar su
      // pantalla (T033 clientes, T041 categorias, T050 personal, T057 novedades,
      // T064 zonas-desfavorables, T070 parametros, T086/T093 resumenes). Todas
      // heredan la protección del guard de sesión del path padre.
    ]
  }
];
