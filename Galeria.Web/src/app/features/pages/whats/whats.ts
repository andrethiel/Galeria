import { ResponseHandlerService } from './../../../core/services/response-handler.service';
import { Component, OnInit, inject } from '@angular/core';
import { WhatsService } from '../../../core/services/whats.service';
import { WhatsResponse } from '../../../core/models/response/WhatsResponse';
import QRCode from 'qrcode';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-whats',
  imports: [CommonModule],
  templateUrl: './whats.html',
})
export class WhatsComponent implements OnInit {
  whatsResponse!: WhatsResponse;
  whatsService = inject(WhatsService);
  responseHandler = inject(ResponseHandlerService);

  ngOnInit() {
    this.whatsService.obterCodigo().subscribe({
      next: (response) => {
        this.responseHandler.handle(response, (data) => {
          this.whatsResponse = data;
        });
      },
      error: (error) => this.responseHandler.handleErro(error),
    });
  }
}
