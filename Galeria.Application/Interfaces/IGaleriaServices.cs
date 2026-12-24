using Galeria.Application.DTOs.Request;
using Galeria.Application.DTOs.Request.Create;
using Galeria.Application.DTOs.Request.Edit;
using Galeria.Application.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Galeria.Application.Interfaces
{
    public interface IGaleriaServices
    {
        Task<GaleriaResponse> CadastroGaleria(GaleriaCreateRequest model);
        Task<GaleriaResponse> EditarGaleria(GaleriaEditRequest model);
        Task<PaginacaoResponse<GaleriaResponse>> ListarGalerias(int page, int pageSize);
        Task<PaginacaoResponse<GaleriaResponse>> FiltrarGalerias(GaleriaRequest model);
        Task<GaleriaResponse> ObterGaleria(int id);
        Task ExcluirGaleria(int id);
        Task<GaleriaResponse> GaleriaPublicar(int idGaleria);
        Task<GaleriaCliente> GaleriaCliente(string senha, string token, int page = 1, int pageSize = 30);
        Task GerarZipGaleria(string senha, string token, int idGaleria, Stream outputStream, CancellationToken cancellationToken);
    }
}
