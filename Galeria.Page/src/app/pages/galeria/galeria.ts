import { AfterViewInit, Component, ElementRef, inject, OnDestroy, signal, ViewChild } from '@angular/core';
import { GaleriaService } from '../../services/galeria.service';
import { GaleriaCliente } from '../../models/GaleriaCliente';
import { GaleriaImagem } from '../../models/GaleriaImagem';

@Component({ selector: 'app-galeria', imports: [], templateUrl: './galeria.html' })
export class Galeria implements AfterViewInit, OnDestroy {
  private readonly pageSize = 30;
  private readonly galeriaService = inject(GaleriaService);
  @ViewChild('galleryContent') private galleryContent?: ElementRef<HTMLElement>;
  @ViewChild('loadMoreTrigger') private loadMoreTrigger?: ElementRef<HTMLElement>;
  private loadMoreObserver?: IntersectionObserver;
  private senha = '';
  private token = '';
  private page = 1;

  protected readonly galleryTitle = 'Um dia para lembrar';
  protected readonly galleryDescription = 'Uma coleção de momentos especiais, organizada para contar a história completa.';
  protected sections: GaleriaCliente = { id: 0, imagemPrincipal: '', secoes: [], totalImagens: 0, pagina: 1, tamanhoPagina: this.pageSize, temMais: false };
  protected readonly featuredImage = signal<GaleriaImagem>({ url: '' });
  protected readonly selectedPhoto = signal<GaleriaImagem | null>(null);
  protected readonly loadingMore = signal(false);
  protected readonly hasMore = signal(false);

  constructor() {
    const [senha, token] = window.location.pathname.split('/').filter(Boolean).slice(0, 2);
    if (senha && token) {
      this.senha = senha;
      this.token = token;
      this.loadGallery();
    }
  }

  ngAfterViewInit(): void {
    this.loadMoreObserver = new IntersectionObserver((entries) => {
      if (entries[0]?.isIntersecting && this.hasMore() && !this.loadingMore()) this.loadNextPage();
    }, { rootMargin: '500px' });
    if (this.loadMoreTrigger) this.loadMoreObserver.observe(this.loadMoreTrigger.nativeElement);
  }

  ngOnDestroy(): void { this.loadMoreObserver?.disconnect(); }
  protected selectPhoto(photo: GaleriaImagem): void { this.selectedPhoto.set(photo); }
  protected closePhoto(): void { this.selectedPhoto.set(null); }
  protected scrollToGallery(): void { this.galleryContent?.nativeElement.scrollIntoView({ behavior: 'smooth' }); }
  protected scrollToSection(id: string): void { document.getElementById(id)?.scrollIntoView({ behavior: 'smooth' }); }

  protected downloadGallery(): void {
    if (!this.sections.id) return;
    const link = document.createElement('a');
    link.href = this.galeriaService.urlDownload(this.senha, this.token, this.sections.id);
    link.download = `galeria-${this.sections.id}.zip`;
    document.body.appendChild(link);
    link.click();
    link.remove();
  }

  private loadGallery(): void {
    this.loadingMore.set(true);
    this.galeriaService.obterGaleria(this.senha, this.token, 1, this.pageSize).subscribe({
      next: (response) => {
        if (!response.success) return;
        this.sections = response.data;
        this.page = response.data.pagina;
        this.hasMore.set(response.data.temMais);
        const firstPhoto = this.sections.secoes.flatMap((section) => section.imagens)[0];
        this.featuredImage.set(this.sections.imagemPrincipal ? { url: this.sections.imagemPrincipal } : (firstPhoto ?? { url: '' }));
      },
      error: (error) => console.error('Não foi possível carregar a galeria.', error),
      complete: () => this.loadingMore.set(false),
    });
  }

  private loadNextPage(): void {
    this.loadingMore.set(true);
    this.galeriaService.obterGaleria(this.senha, this.token, this.page + 1, this.pageSize).subscribe({
      next: (response) => {
        if (!response.success) return;
        const nextSections = new Map(response.data.secoes.map((section) => [section.nome, section]));
        this.sections = {
          ...this.sections,
          pagina: response.data.pagina,
          temMais: response.data.temMais,
          secoes: this.sections.secoes.map((section) => ({ ...section, imagens: [...section.imagens, ...(nextSections.get(section.nome)?.imagens ?? [])] })),
        };
        this.page = response.data.pagina;
        this.hasMore.set(response.data.temMais);
      },
      error: (error) => console.error('Não foi possível carregar mais imagens.', error),
      complete: () => this.loadingMore.set(false),
    });
  }
}
