import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ResponseEventDto, CreateEventDto, UpdateEventDto } from '../models/event.model';
import { PagedResult } from '../models/paged-result.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class EventService {
  private apiUrl = `${environment.apiUrl}/api/Events`;

  constructor(private http: HttpClient) {}

  getAllEvents(pageNumber: number = 1, pageSize: number = 10): Observable<PagedResult<ResponseEventDto>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());
    return this.http.get<PagedResult<ResponseEventDto>>(this.apiUrl, { params });
  }

  getEventById(id: number): Observable<ResponseEventDto> {
    return this.http.get<ResponseEventDto>(`${this.apiUrl}/${id}`);
  }

  searchEventsByName(name: string): Observable<ResponseEventDto[]> {
    const params = new HttpParams().set('name', name);
    return this.http.get<ResponseEventDto[]>(`${this.apiUrl}/search`, { params });
  }

  createEvent(event: CreateEventDto): Observable<ResponseEventDto> {
    return this.http.post<ResponseEventDto>(this.apiUrl, event);
  }

  updateEvent(id: number, event: UpdateEventDto): Observable<ResponseEventDto> {
    return this.http.put<ResponseEventDto>(`${this.apiUrl}/${id}`, event);
  }

  deleteEvent(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
