import { Routes } from '@angular/router';

import { LoginComponent } from './auth/login/login.component';
import { sessionGuard } from './auth/session.guard';
import { CategoriasComponent } from './categorias/categorias.component';
import { ClientesComponent } from './clientes/clientes.component';
import { NovedadesComponent } from './novedades/novedades.component';
import { ParametrosComponent } from './parametros/parametros.component';
import { PersonalComponent } from './personal/personal.component';
import { ZonasDesfavorablesComponent } from './zonas-desfavorables/zonas-desfavorables.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  {
    path: '',
    canActivate: [sessionGuard],
    children: [
      { path: 'clientes', component: ClientesComponent },
      { path: 'categorias', component: CategoriasComponent },
      { path: 'clientes/:clienteId/personal', component: PersonalComponent },
      { path: 'personal/:personalId/novedades', component: NovedadesComponent },
      { path: 'zonas-desfavorables', component: ZonasDesfavorablesComponent },
      { path: 'parametros', component: ParametrosComponent },
      // Cada historia de usuario agrega su ruta hija acá al implementar su pantalla
      // (T086/T093 resumenes). Todas heredan la protección del guard de sesión del
      // path padre.
      // Redirect temporal a la primera pantalla disponible; debería apuntar a
      // "resumenes" (Historia 1, el objetivo central del PRD) una vez implementada.
      { path: '', redirectTo: 'clientes', pathMatch: 'full' }
    ]
  }
];
