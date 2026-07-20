import { Routes } from '@angular/router';

import { LoginComponent } from './auth/login/login.component';
import { sessionGuard } from './auth/session.guard';
import { CategoriasComponent } from './categorias/categorias.component';
import { ClientesComponent } from './clientes/clientes.component';
import { NovedadesComponent } from './novedades/novedades.component';
import { ParametrosComponent } from './parametros/parametros.component';
import { PersonalComponent } from './personal/personal.component';
import { ResumenesComponent } from './resumenes/resumenes.component';
import { ZonasDesfavorablesComponent } from './zonas-desfavorables/zonas-desfavorables.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  {
    path: '',
    canActivate: [sessionGuard],
    children: [
      { path: 'resumenes', component: ResumenesComponent },
      { path: 'clientes', component: ClientesComponent },
      { path: 'categorias', component: CategoriasComponent },
      { path: 'clientes/:clienteId/personal', component: PersonalComponent },
      { path: 'personal/:personalId/novedades', component: NovedadesComponent },
      { path: 'zonas-desfavorables', component: ZonasDesfavorablesComponent },
      { path: 'parametros', component: ParametrosComponent },
      // Cada historia de usuario agrega su ruta hija acá al implementar su pantalla
      // (T093 acción de envío se agrega a esta misma pantalla de resumenes). Todas
      // heredan la protección del guard de sesión del path padre.
      { path: '', redirectTo: 'resumenes', pathMatch: 'full' }
    ]
  }
];
