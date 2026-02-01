import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateEngineerDto, EngineerDto } from '../models/engineer.model';

export interface PaginatedResult<T> {
  items: T[];
  metadata: {
    totalCount: number;
    pageSize: number;
    currentPage: number;
    totalPages: number;
  };
}

@Injectable({
  providedIn: 'root',
})
export class EngineerService {
  private http = inject(HttpClient);
  private apiUrl = 'https://localhost:5001/api/engineers';

  createEngineer(createDto: CreateEngineerDto): Observable<EngineerDto> {
    return this.http.post<EngineerDto>(this.apiUrl, createDto);
  }

  getEngineers(
    pageNumber: number = 1,
    pageSize: number = 10,
  ): Observable<PaginatedResult<EngineerDto>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());

    return this.http.get<PaginatedResult<EngineerDto>>(this.apiUrl, { params });
  }

  getEngineerById(id: number): Observable<EngineerDto> {
    return this.http.get<EngineerDto>(`${this.apiUrl}/${id}`);
  }

  updateEngineer(id: number, updateDto: CreateEngineerDto): Observable<EngineerDto> {
    return this.http.put<EngineerDto>(`${this.apiUrl}/${id}`, updateDto);
  }

  deleteEngineer(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
