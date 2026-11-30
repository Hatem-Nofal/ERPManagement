import { Injectable, inject } from '@angular/core';
import { RestService } from '@abp/ng.core';
import { Observable } from 'rxjs';

export interface ProjectDto { id: string; code: string; name: string; startDate: string; plannedEndDate: string; projectManagerId: string; priority: number; status: number; }
export interface PagedResult<T> { items: T[]; totalCount: number; }
export interface ProjectInput { code: string; name: string; description?: string; startDate: string; plannedEndDate: string; projectManagerId: string; priority: number; notes?: string; }

@Injectable({ providedIn: 'root' })
export class ProjectApiService {
  private readonly rest = inject(RestService);
  getList(skipCount = 0, maxResultCount = 10, filter = ''): Observable<PagedResult<ProjectDto>> {
    return this.rest.request({ method: 'GET', url: '/api/app/project', params: { skipCount, maxResultCount, filter } });
  }
  get(id: string): Observable<ProjectDto> { return this.rest.request({ method: 'GET', url: `/api/app/project/${id}` }); }
  create(input: ProjectInput): Observable<ProjectDto> { return this.rest.request({ method: 'POST', url: '/api/app/project', body: input }); }
  update(id: string, input: ProjectInput): Observable<ProjectDto> { return this.rest.request({ method: 'PUT', url: `/api/app/project/${id}`, body: input }); }
  delete(id: string): Observable<void> { return this.rest.request({ method: 'DELETE', url: `/api/app/project/${id}` }); }
}
