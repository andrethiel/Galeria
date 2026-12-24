import { GaleriaSecao } from './GaleriaSecao';

export interface GaleriaCliente {
  id: number;
  imagemPrincipal: string;
  secoes: GaleriaSecao[];
  totalImagens: number;
  pagina: number;
  tamanhoPagina: number;
  temMais: boolean;
}
