import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { LocalizationPipe } from '@abp/ng.core';
import { DatePipe } from '@angular/common';
import { ActivityApiService, ActivityDto } from './activity-api.service';

@Component({ selector: 'app-activity-list', standalone: true, imports: [LocalizationPipe, DatePipe], templateUrl: './activity-list.component.html', changeDetection: ChangeDetectionStrategy.OnPush })
export class ActivityListComponent implements OnInit { private readonly api = inject(ActivityApiService); readonly items = signal<ActivityDto[]>([]); ngOnInit() { this.api.getList().subscribe(r => this.items.set(r.items)); } }
