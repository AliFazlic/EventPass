import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Performer } from '../models/performer.model';
import { UpdatePerformerDto } from '../dtos/performers/UpdatePerformerDto';
import { CreatePerformerDto } from '../dtos/performers/CreatePerformerDto';
import { Observable } from 'rxjs';
import { PagedResult } from '../models/paged-result.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PerformerService {
  private readonly baseUrl = `${environment.apiUrl}/api/performers`;

  constructor(private http: HttpClient) {}

  getAll(pageNumber: number = 1, pageSize: number = 10): Observable<PagedResult<Performer>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());
    return this.http.get<PagedResult<Performer>>(this.baseUrl, { params });
  }

  getById(id: number): Observable<Performer> {
    return this.http.get<Performer>(`${this.baseUrl}/${id}`);
  }

  create(dto: CreatePerformerDto): Observable<Performer> {
    return this.http.post<Performer>(this.baseUrl, dto);
  }

  update(id: number, dto: UpdatePerformerDto): Observable<Performer> {
    return this.http.put<Performer>(`${this.baseUrl}/${id}`, dto);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
