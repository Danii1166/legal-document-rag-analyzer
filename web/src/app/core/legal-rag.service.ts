import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { MatterSummary, ReportDto, SearchResponse } from './models';

@Injectable({ providedIn: 'root' })
export class LegalRagService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiBaseUrl;

  listMatters(): Observable<MatterSummary[]> {
    return this.http.get<MatterSummary[]>(`${this.baseUrl}/api/v1/matters`);
  }

  search(matterId: string, query: string, topK = 5): Observable<SearchResponse> {
    return this.http.post<SearchResponse>(
      `${this.baseUrl}/api/v1/matters/${matterId}/search`,
      { query, topK }
    );
  }

  generateReport(matterId: string, claimSummary: string, topK = 4): Observable<ReportDto> {
    return this.http.post<ReportDto>(
      `${this.baseUrl}/api/v1/matters/${matterId}/reports`,
      { claimSummary, topK }
    );
  }
}
