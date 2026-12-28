import { UsuarioResponse } from './UsuarioResponse';

export interface LoginResponse {
  token: string;
  expiraEm: string;
  usuario: UsuarioResponse;
}
