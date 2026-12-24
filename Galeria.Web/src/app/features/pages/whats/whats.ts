import { ResponseHandlerService } from './../../../core/services/response-handler.service';
import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { WhatsService } from '../../../core/services/whats.service';
import { WhatsResponse } from '../../../core/models/response/WhatsResponse';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-whats',
  imports: [CommonModule],
  templateUrl: './whats.html',
})
export class WhatsComponent implements OnInit, OnDestroy {
  whatsResponse: WhatsResponse = {
    conectado: false,
    status: 'Iniciando',
    qrCode: '',
  };
  feedback = '';

  whatsService = inject(WhatsService);
  responseHandler = inject(ResponseHandlerService);

  private pollTimer: ReturnType<typeof setTimeout> | undefined;
  private destroyed = false;

  ngOnInit(): void {
    this.consultarStatus();
  }

  ngOnDestroy(): void {
    this.destroyed = true;
    if (this.pollTimer !== undefined) {
      clearTimeout(this.pollTimer);
    }
  }

  private consultarStatus(): void {
    this.whatsService.obterStatus().subscribe({
      next: (response) => {
        if (this.destroyed) {
          return;
        }

        const sucesso = this.responseHandler.handle(response, (data) => {
          this.whatsResponse = data;
        });

        if (
          sucesso &&
          !this.whatsResponse.conectado &&
          this.whatsResponse.status === 'disconnected'
        ) {
          this.pollTimer = setTimeout(() => this.consultarStatus(), 2000);
        }
      },
      error: (error) => {
        console.error('Erro ao consultar status do WhatsApp:', error);
        if (!this.destroyed) {
          this.responseHandler.handleErro(error);
        }
      },
    });
  }

  desconectar(): void {
    this.whatsService.desconectar().subscribe({
      next: (response) => {
        this.responseHandler.handle(response, () => {
          this.feedback = 'Desconectado com sucesso.';
          this.consultarStatus();
        });
      },
      error: (error) => {
        console.error('Erro ao desconectar do WhatsApp:', error);
        this.responseHandler.handleErro(error);
      },
    });
  }
}
