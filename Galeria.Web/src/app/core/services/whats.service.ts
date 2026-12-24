import { Injectable } from '@angular/core';
import { environment } from '../../environments/environments';
import { HttpService } from './http.service';
import { WhatsResponse } from '../models/response/WhatsResponse';

@Injectable({
  providedIn: 'root',
})
export class WhatsService {
  private readonly api = 'http://whatsapp-server.runasp.net';
  private readonly app = 'galeria';

  constructor(private readonly http: HttpService) {}

  obterStatus() {
    return this.http.get<WhatsResponse>(`${this.api}/Whatsapp/${this.app}/qr`);
  }

  desconectar() {
    return this.http.delete(`${this.api}/Whatsapp/${this.app}`);
  }
}
