import { Routes } from '@angular/router';

// Cada historia de usuario agrega su propia ruta lazy-loaded acá al implementar su
// pantalla (T021 login, T033 clientes, T041 categorias, T050 personal, T057
// novedades, T064 zonas-desfavorables, T070 parametros, T086/T093 resumenes).
// Todas las rutas salvo /login deben protegerse con el guard de sesión de la
// Historia 9 (frontend/src/app/auth/session.guard.ts, implementado en T022) una vez
// que exista.
export const routes: Routes = [];
