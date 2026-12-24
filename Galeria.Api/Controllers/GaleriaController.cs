using Galeria.Api.Controllers.Response;
using Galeria.Application.DTOs.Request;
using Galeria.Application.DTOs.Request.Create;
using Galeria.Application.DTOs.Request.Edit;
using Galeria.Application.Interfaces;
using Galeria.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Galeria.Api.Controllers
{
    [ApiController]
    public class GaleriaController(IGaleriaServices _galeriaServices) : ControllerBase
    {
        private static readonly SemaphoreSlim _zipSemaphore = new(1, 1);

        [HttpPost]
        [Route("/CadastrarGaleria")]
        public async Task<IActionResult> CadastrarGaleria([FromBody] GaleriaCreateRequest galeria)
        {
            var galeriaResponse = await _galeriaServices.CadastroGaleria(galeria);
            return Ok(BaseResponseFactory.Success(galeriaResponse));
        }

        [HttpPost]
        [Route("/EditarGaleria")]
        public async Task<IActionResult> EditarGaleria([FromBody] GaleriaEditRequest galeria)
        {
            var galeriaResponse = await _galeriaServices.EditarGaleria(galeria);
            return Ok(BaseResponseFactory.Success(galeriaResponse));
        }

        [HttpPost]
        [Route("/FiltrarGaleria")]
        public async Task<IActionResult> FiltrarGaleria([FromBody] GaleriaRequest galeria)
        {
            var galeriaResponse = await _galeriaServices.FiltrarGalerias(galeria);
            return Ok(BaseResponseFactory.Success(galeriaResponse));
        }

        [HttpGet]
        [Route("/Galerias")]
        public async Task<IActionResult> ListarGalerias([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var galerias = await _galeriaServices.ListarGalerias(page, pageSize);
            return Ok(BaseResponseFactory.Success(galerias));
        }

        [HttpGet]
        [Route("/Galerias/{id:int}")]
        public async Task<IActionResult> ObterGaleria(int id)
        {
            var galeria = await _galeriaServices.ObterGaleria(id);
            return Ok(BaseResponseFactory.Success(galeria));
        }

        [HttpDelete]
        [Route("Galerias/Excluir/{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            await _galeriaServices.ExcluirGaleria(id);
            return Ok(BaseResponseFactory.Success());
        }

        [HttpGet]
        [Route("Galerias/Publicar")]
        public async Task<IActionResult> Publicar(int idGaleria)
        {
            var galeria = await _galeriaServices.GaleriaPublicar(idGaleria);
            return Ok(BaseResponseFactory.Success(galeria));
        }

        [HttpGet]
        [Route("GaleriaCliente/{senha}/{token}")]
        public async Task<IActionResult> GaleriaCliente(string senha, string token, [FromQuery] int page = 1, [FromQuery] int pageSize = 30)
        {
            var galeria = await _galeriaServices.GaleriaCliente(senha, token, page, pageSize);
            return Ok(BaseResponseFactory.Success(galeria));
        }

        [HttpGet]
        [Route("/Download/{senha}/{token}")]
        public async Task<IActionResult> Download(string senha, string token, int idGaleria)
        {
            await _zipSemaphore.WaitAsync(HttpContext.RequestAborted);

            try
            {
                Response.ContentType = "application/zip";

                Response.Headers.Append(
                    "Content-Disposition",
                    $"attachment; filename=\"galeria-{idGaleria}.zip\""
                );

                await _galeriaServices.GerarZipGaleria(
                    senha,
                    token,
                    idGaleria,
                    Response.Body,
                    HttpContext.RequestAborted);

                return new EmptyResult();
            }
            finally
            {
                _zipSemaphore.Release();
            }

        }
    }
}
