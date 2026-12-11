import { Injectable } from '@angular/core';
import { environment } from '../../environments/environments';
import { HttpService } from './http.service';
import { WhatsResponse } from '../models/response/WhatsResponse';

@Injectable({
  providedIn: 'root',
})
export class WhatsService {
  private readonly api = environment.apiUrl;

  constructor(private readonly http: HttpService) {}

  obterCodigo() {
    return this.http.get<WhatsResponse>(`${this.api}/Whatsapp`);
  }
}
