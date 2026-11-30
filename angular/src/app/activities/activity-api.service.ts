import { Injectable, inject } from '@angular/core';
import { RestService } from '@abp/ng.core';
import { Observable } from 'rxjs';
export interface ActivityDto { id: string; code: string; name: string; dueDate: string; status: number; progressPercentage: number; }
export interface PagedResult<T> { items: T[]; totalCount: number; }
@Injectable({ providedIn: 'root' }) export class ActivityApiService { private readonly rest = inject(RestService); getList(): Observable<PagedResult<ActivityDto>> { return this.rest.request({ method: 'GET', url: '/api/app/activity', params: { skipCount: 0, maxResultCount: 25 } }); } }
