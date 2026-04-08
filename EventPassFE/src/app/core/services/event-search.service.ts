import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { EventSearchResultDto } from '../models/event-search-result.dto';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class EventSearchService {
  private baseUrl = `${environment.apiUrl}/api/Events`;

  constructor(private http: HttpClient) {}

  searchEvents(query: string): Observable<EventSearchResultDto[]> {
    return this.http.get<EventSearchResultDto[]>(`${this.baseUrl}/fulltext-search?query=${encodeURIComponent(query)}`);
  }
}
