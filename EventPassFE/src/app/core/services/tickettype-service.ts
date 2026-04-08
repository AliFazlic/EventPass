import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ResponseTicketTypeDto } from '../dtos/tickettype/ResponseTicketTypeDto';
import { CreateUpdateTicketTypeDto } from '../dtos/tickettype/CreateUpdateTicketTypeDto';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class TickettypeService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/api/TicketTypes`;

  getTicketTypesByEventId(eventId: number) {
    return this.http.get<ResponseTicketTypeDto[]>(`${this.apiUrl}/ByEvent/${eventId}`);
  }

  addTicketType(newTicket: CreateUpdateTicketTypeDto) {
    return this.http.post(this.apiUrl, newTicket);
  }

  deleteTicketType(ticketTypeId: number) {
    return this.http.delete(`${this.apiUrl}/${ticketTypeId}`);
  }

  orderTicketType(eventId: number, orderBy: string) {
    return this.http.get<ResponseTicketTypeDto[]>(`${this.apiUrl}/ByEvent/${eventId}/order?orderBy=${orderBy}`);
  }
}
