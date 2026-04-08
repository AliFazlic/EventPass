import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class SearchService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/api/Search`;

  getSearchSuggestions(searchTerm: string): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/suggestions?term=${searchTerm}`);
  }
}
