using Galeria.Domain.Interfaces;
using Galeria.Domain.Models;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore;
using Galeria.Infrastructure.Context;
using System.Linq.Expressions;

namespace Galeria.Infrastructure.Repository
{
    public class GaleriaImagemRepository(IRepositoryBase<GaleriaImagem> repositoryBase, DataContext context) : IGaleriaImagemRepository
    {
        public GaleriaImagem InserirGaleriaImagem(GaleriaImagem imagem) => repositoryBase.Adicionar(imagem);

        public Task<GaleriaImagem?> ObterGaleriaImagem(int id, Func<IQueryable<GaleriaImagem>, IIncludableQueryable<GaleriaImagem, object>> include = null) => repositoryBase.ObterPorId(id, include);

        public Task<List<GaleriaImagem>> ListarPorSecao(int galeriaSecaoId) =>
            repositoryBase.Filtrar(imagem => imagem.GaleriaSecaoId == galeriaSecaoId);

        public void ExcluirGaleriaImagem(GaleriaImagem imagem) => repositoryBase.Remover(imagem);

        public Task<GaleriaImagem> ObterImagemPorId(int id) => repositoryBase.ObterPorId(id);

        public Task<GaleriaImagem> EditarGaleriaImagem(GaleriaImagem model) => repositoryBase.Editar(model);

        public Task<List<GaleriaImagem>> FiltarImagens(Expression<Func<GaleriaImagem, bool>> filter, Func<IQueryable<GaleriaImagem>, IIncludableQueryable<GaleriaImagem, object>> include = null) =>
             repositoryBase.Filtrar(filter, include);

        public Task<int> ContarPorSecoes(IEnumerable<int> secaoIds) =>
            context.GaleriaImagem.CountAsync(imagem => secaoIds.Contains(imagem.GaleriaSecaoId));

        public Task<List<GaleriaImagem>> ListarPorSecoes(IEnumerable<int> secaoIds, int skip, int take) =>
            context.GaleriaImagem
                .Where(imagem => secaoIds.Contains(imagem.GaleriaSecaoId))
                .OrderBy(imagem => imagem.GaleriaSecaoId)
                .ThenBy(imagem => imagem.Id)
                .Skip(skip)
                .Take(take)
                .AsNoTracking()
                .ToListAsync();

        public Task<GaleriaImagem?> ObterPrincipalOuPrimeiraPorGaleria(int galeriaId) =>
            context.GaleriaImagem
                .Where(imagem => context.GaleriaSecao.Any(secao => secao.Id == imagem.GaleriaSecaoId && secao.GaleriaId == galeriaId))
                .OrderByDescending(imagem => imagem.ImagemPrincipal == true)
                .ThenBy(imagem => imagem.GaleriaSecaoId)
                .ThenBy(imagem => imagem.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
    }
}
