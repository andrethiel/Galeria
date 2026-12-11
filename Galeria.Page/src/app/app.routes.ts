import { Routes } from '@angular/router';
import { Index } from './pages/index/index';
import { Galeria } from './pages/galeria/galeria';
import { Erro } from './pages/erro/erro';

export const routes: Routes = [
  // Página principal sem credenciais.
  { path: '', component: Index },
  { path: 'erro', component: Erro },

  // A galeria só existe quando os dois parâmetros estão presentes.
  { path: ':senha/:token', component: Galeria },

  // Qualquer URL inválida volta para a página principal.
  { path: '**', redirectTo: '' },
];
