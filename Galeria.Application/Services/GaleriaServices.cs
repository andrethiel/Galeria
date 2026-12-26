using Galeria.Application.DTOs;
using Galeria.Application.DTOs.Request;
using Galeria.Application.DTOs.Request.Create;
using Galeria.Application.DTOs.Request.Edit;
using Galeria.Application.DTOs.Response;
using Galeria.Application.Exceptions;
using Galeria.Application.Helpers;
using Galeria.Application.Interfaces;
using Galeria.Application.Utils;
using Galeria.Domain.Enums;
using Galeria.Domain.Interfaces;
using Galeria.Domain.Models;
using LinqKit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO.Compression;
using System.Linq.Dynamic.Core.Tokenizer;
using System.Text;

namespace Galeria.Application.Services
{
    public class GaleriaServices(
        IGaleriaRepository _galeriaRepository,
        IGaleriaImagemRepository _galeriaImagemRepository,
        IOptions<CloudflareR2Settings> settings,
        IR2StorageService _r2StorageService,
        IConfiguracaoEmailServices _configuracaoEmailServices,
        IWhatsAppServices _whatsAppServices, 
        IHttpContextAccessor _httpContextAccessor,
        IUnitOfWork _unitOfWork,
        IServiceScopeFactory _serviceScopeFactory,
        ILogger<GaleriaServices> _logger,
        IHostEnvironment _environment) : IGaleriaServices
    {
        public async Task<GaleriaResponse> CadastroGaleria(GaleriaCreateRequest model)
        {
            var galeria = await _galeriaRepository.FiltrarGalerias(g => g.ClienteId == model.ClienteId && g.Status == Domain.Enums.StatusGaleria.Publicada);

            if (galeria.Any())
            {
                throw new ServicesException("Cliente já possui uma galeria publicada.");
            }

            var galeriaModel = Domain.Models.Galeria.Criar(model.ClienteId, null, model.Status, null, null);

            var insertedGaleria = await _galeriaRepository.CadastroGaleria(galeriaModel);
            return MapResponse(insertedGaleria);
        }

        public async Task<GaleriaResponse> EditarGaleria(GaleriaEditRequest model)
        {
            var galeria = await _galeriaRepository.ObterGaleriaPorId(model.Id, x => x.Include(y => y.Cliente));

            if (galeria == null)
                throw new ServicesException("Galeria não encontrada");

            if (galeria.Status == StatusGaleria.Publicada)
                throw new ServicesException("Galeria já publicada");

            galeria.Atualizar(galeria.ClienteId, SlugHelper.Gerar(model.Slug), galeria.Status, Convert.ToDateTime(model.DataPublicacao), Convert.ToDateTime(model.DataExpiracao));

            var galeriaEntity = await _galeriaRepository.EditarGaleria(galeria);

            return MapResponse(galeriaEntity);
        }

        public async Task<GaleriaResponse> GaleriaPublicar(int idGaleria)
        {
            var galeria = await _galeriaRepository.ObterGaleriaPorId(idGaleria, x => x.Include(y => y.Cliente));

            if (galeria == null)
                throw new ServicesException("Galeria não encontrada");

            if (galeria.Slug == null)
                throw new ServicesException("Galeria sem nome");

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                if(!galeria.Notificado)
                {
                    var link = $"https://www.studiolizandrathiel.com.br/{galeria.SenhaHash}/{galeria.Token}";

                    await _whatsAppServices.EnviarMensagem("galeria", galeria.Cliente.Telefone, MontarMensagem(galeria.Cliente.Nome, link));

                    await _configuracaoEmailServices.EnviarEmailGaleiraPronta(galeria.Cliente.Email, link);
                }

                galeria.PublicarGaleria(idGaleria);
                var galeriaEntity = await _galeriaRepository.AtualizarGaleria(galeria);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return MapResponse(galeriaEntity);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<PaginacaoResponse<GaleriaResponse>> ListarGalerias(int page, int pageSize)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);

            var resultado = await _galeriaRepository.ListarGalerias(x => x.Include(y => y.GaleriaSecao).ThenInclude(x => x.GaleriaImagem), page, pageSize);
            return new PaginacaoResponse<GaleriaResponse>
            {
                Items = resultado.Select(galeria => MapResponse(galeria)).ToList(),
                Page = page,
                PageSize = pageSize,
                TotalItems = resultado.Count(),
                HasNextPage = page * pageSize < resultado.Count(),
            };
        }

        public async Task<GaleriaResponse?> ObterGaleria(int id)
        {
            var galerias = await _galeriaRepository.FiltrarGalerias(
                galeria => galeria.Id == id,
                query => query.Include(x => x.Cliente).Include(galeria => galeria.GaleriaSecao));

            var galeria = galerias.FirstOrDefault();
            return galeria is null ? null : MapResponse(galeria);
        }

        private GaleriaResponse MapResponse(Domain.Models.Galeria model, bool incluirCliente = true)
        {
            return new GaleriaResponse
            {
                Id = model.Id,
                Guid = model.Guid,
                ClienteId = model.ClienteId,
                Slug = model.Slug,
                Status = model.Status,
                DataPublicacao = model.DataPublicacao,
                DataExpiracao = model.DataExpiracao,
                TotalImagens = model.GaleriaSecao is null ? 0 : TotalImagens(model.GaleriaSecao),
                ImagemPrincipal = model.GaleriaSecao is null ? "" : ImagemPrincipal(model.GaleriaSecao),
                Secoes = model.GaleriaSecao?.Select(secao => new GaleriaSecaoResponse
                {
                    Id = secao.Id,
                    Guid = secao.Guid,
                    Nome = secao.Nome,
                }).ToList() ?? new List<GaleriaSecaoResponse>(),
                Cliente = !incluirCliente || model.Cliente is null ? null : new ClienteResponse
                {
                    Id = model.Cliente.Id,
                    Guid = model.Cliente.Guid,
                    Nome = model.Cliente.Nome,
                    Email = model.Cliente.Email,
                }
            };
        }

        private string ImagemPrincipal(List<GaleriaSecao> secoes)
        {
            var imagemPrincipal = secoes?
                .SelectMany(secao => secao.GaleriaImagem ?? new List<GaleriaImagem>())
                .FirstOrDefault(x => x.ImagemPrincipal == true);

            // Se não houver uma imagem marcada, usa a primeira imagem disponível.
            imagemPrincipal ??= secoes?
                .SelectMany(secao => secao.GaleriaImagem ?? new List<GaleriaImagem>())
                .FirstOrDefault();
            if (imagemPrincipal is null)
            {
                return string.Empty;
            }

            return ArquivoImagem.FormataURLR2(imagemPrincipal.NomeArquivo, settings.Value.URLApi);
        }
        private int TotalImagens(List<GaleriaSecao> galerias)
        {
            return galerias?.Sum(x => x.GaleriaImagem?.Count ?? 0) ?? 0;
        }

        public async Task ExcluirGaleria(int id)
        {
            var galeria = await _galeriaRepository.ObterGaleriaPorId(id, x => x.Include(x => x.GaleriaSecao).ThenInclude(x => x.GaleriaImagem));

            if (galeria is null)
                throw new ServicesException("Galeria não encontrada");

            var arquivos = galeria.GaleriaSecao
                .SelectMany(secao => secao.GaleriaImagem ?? new List<GaleriaImagem>())
                .Select(imagem => imagem.NomeArquivo)
                .ToList();

            await _galeriaRepository.ExcluirGaleria(galeria);

            // A exclusão da galeria já foi concluída. A limpeza dos arquivos pode
            // continuar em segundo plano para que a requisição não bloqueie a tela.
            _ = Task.Run(async () =>
            {
                try
                {
                    using var scope = _serviceScopeFactory.CreateScope();
                    var storageService = scope.ServiceProvider.GetRequiredService<IR2StorageService>();

                    foreach (var arquivo in arquivos)
                    {
                        await storageService.DeleteAsync(arquivo);
                        ArquivoImagem.DeletaArquivo(arquivo);
                    }
                }
                catch (Exception exception)
                {
                    _logger.LogError(exception, "Erro ao excluir os arquivos da galeria {GaleriaId}", id);
                }
            });
        }

        public async Task<PaginacaoResponse<GaleriaResponse>> FiltrarGalerias(GaleriaRequest model)
        {
            var filter = PredicateBuilder.New<Domain.Models.Galeria>(true);

            if (!string.IsNullOrEmpty(model.NomeCliente))
                filter = filter.And(x => x.Cliente.Nome.Contains(model.NomeCliente));

            if (model.TipoEnsaio.HasValue)
                filter = filter.And(x => x.Cliente.TipoEnsaio == (TipoEnsaio)model.TipoEnsaio.Value);

            if (model.DataPublicacao.HasValue)
                filter = filter.And(x => x.DataPublicacao == model.DataPublicacao);

            var galerias = await _galeriaRepository.FiltrarGalerias(
                filter,
                x => x.Include(y => y.GaleriaSecao).ThenInclude(x => x.GaleriaImagem));

            if (!galerias.Any())
                return new PaginacaoResponse<GaleriaResponse>();



            return new PaginacaoResponse<GaleriaResponse>
            {
                Items = galerias.Select(galeria => MapResponse(galeria, false)).ToList()
            };
        }

        public async Task<GaleriaCliente> GaleriaCliente(string senha, string token, int page = 1, int pageSize = 30)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 30);
            var galerias = await _galeriaRepository.FiltrarGalerias(x => x.SenhaHash == senha && x.Token == token && x.Status == StatusGaleria.Publicada, y => y.Include(x => x.GaleriaSecao));

            if (!galerias.Any())
                throw new ServicesException("Galeria não encontrada");

            var galeria = galerias.First();
            var secoes = galeria.GaleriaSecao ?? new List<GaleriaSecao>();
            var secaoIds = secoes.Select(secao => secao.Id).ToList();
            var totalImagens = await _galeriaImagemRepository.ContarPorSecoes(secaoIds);
            var imagens = await _galeriaImagemRepository.ListarPorSecoes(secaoIds, (page - 1) * pageSize, pageSize);
            var imagensPorSecao = imagens.GroupBy(imagem => imagem.GaleriaSecaoId).ToDictionary(x => x.Key, x => x.ToList());
            var imagemPrincipal = await _galeriaImagemRepository.ObterPrincipalOuPrimeiraPorGaleria(galeria.Id);

            return new GaleriaCliente
            {
                Id = galeria.Id,
                ImagemPrincipal = imagemPrincipal is null ? string.Empty : ArquivoImagem.FormataURLR2(imagemPrincipal.NomeArquivo, settings.Value.URLApi),
                TotalImagens = totalImagens,
                Pagina = page,
                TamanhoPagina = pageSize,
                TemMais = page * pageSize < totalImagens,
                Secoes = secoes.Select(secao => new GaleriaClienteSecaoResponse
                {
                    Nome = secao.Nome,
                    Imagens = imagensPorSecao.GetValueOrDefault(secao.Id, new List<GaleriaImagem>())
                        .Select(imagem => new GaleriaClienteImagemResponse
                        {
                            Url = ArquivoImagem.FormataURL(imagem.NomeArquivo, _httpContextAccessor, _environment)
                        }).ToList()
                }).ToList()
            };
        }
        public async Task GerarZipGaleria(string senha, string token, int idGaleria, Stream outputStream, CancellationToken cancellationToken)
        {
            var galerias = await _galeriaRepository.FiltrarGalerias(x => x.Id == idGaleria &&
            x.SenhaHash == senha &&
            x.Token == token,
            y => y.Include(x => x.GaleriaSecao).ThenInclude(x => x.GaleriaImagem));

            if (!galerias.Any())
                throw new ServicesException("Galeria não encontrada");

            var imagens = galerias
                .SelectMany(x => x.GaleriaSecao ?? new List<GaleriaSecao>())
                .SelectMany(secao => secao.GaleriaImagem ?? new List<GaleriaImagem>())
                .Where(imagem => !string.IsNullOrWhiteSpace(imagem.NomeArquivo))
                .ToList();

            var caminhoZipTemporario = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.zip");
            try
            {
                await using (var arquivoZip = new FileStream(
                    caminhoZipTemporario,
                    FileMode.CreateNew,
                    FileAccess.ReadWrite,
                    FileShare.None,
                    bufferSize: 81920,
                    FileOptions.Asynchronous | FileOptions.SequentialScan))
                {
                    using (var zip = new ZipArchive(arquivoZip, ZipArchiveMode.Create, leaveOpen: true))
                    {
                        var nomesNoZip = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                        foreach (var imagem in imagens)
                        {
                            cancellationToken.ThrowIfCancellationRequested();

                            var nome = Path.GetFileName(imagem.NomeOriginal);
                            if (string.IsNullOrWhiteSpace(nome))
                                nome = Path.GetFileName(imagem.NomeArquivo);

                            // Evita nomes duplicados e impede que o nome original crie pastas no ZIP.
                            var nomeBase = Path.GetFileNameWithoutExtension(nome);
                            var extensao = Path.GetExtension(nome);
                            var nomeZip = nome;
                            var contador = 1;

                            while (!nomesNoZip.Add(nomeZip))
                                nomeZip = $"{nomeBase}-{contador++}{extensao}";

                            var entrada = zip.CreateEntry(nomeZip, CompressionLevel.Fastest);
                            await using var entradaStream = entrada.Open();
                            await _r2StorageService.DownloadAsync(imagem.NomeArquivo, entradaStream, cancellationToken);
                        }
                    }

                    arquivoZip.Position = 0;
                    await arquivoZip.CopyToAsync(outputStream, 64 * 1024, cancellationToken);
                }
            }
            finally
            {
                if (File.Exists(caminhoZipTemporario))
                    File.Delete(caminhoZipTemporario);
            }
        }

        private string MontarMensagem(string nome, string link)
        {
            return $"""
        Olá, {nome}! Tudo bem? 😊

        Temos uma ótima notícia! Sua galeria de fotos já está publicada e disponível para visualização! 📸

        Agora você pode acessar o link e conferir todos os registros desse momento especial.

        Esperamos que goste de cada detalhe e aproveite para reviver essas lindas lembranças! ❤️

        🔗 Acesse sua galeria: {link}
        """;
        }
    }
}
