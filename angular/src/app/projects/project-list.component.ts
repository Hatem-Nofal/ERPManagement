import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { LocalizationPipe } from '@abp/ng.core';
import { RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { ProjectApiService, ProjectDto } from './project-api.service';

@Component({
  selector: 'app-project-list',
  standalone: true,
  imports: [LocalizationPipe, RouterLink, DatePipe],
  templateUrl: './project-list.component.html',
  styleUrl: './project-list.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectListComponent implements OnInit {
  private readonly api = inject(ProjectApiService);
  readonly projects = signal<ProjectDto[]>([]);
  readonly totalCount = signal(0);
  readonly loading = signal(false);
  ngOnInit() { this.load(); }
  load() { this.loading.set(true); this.api.getList().subscribe({ next: result => { this.projects.set(result.items); this.totalCount.set(result.totalCount); this.loading.set(false); }, error: () => this.loading.set(false) }); }
  remove(project: ProjectDto) { if (confirm(`Delete ${project.name}?`)) this.api.delete(project.id).subscribe(() => this.load()); }
}
