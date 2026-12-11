export interface ClienteCreateRequest {
  nome: string | null;
  email: string | null;
  telefone: string | null;
  tipoEnsaio: number | null;
  reaproveitar: boolean | null;
}
