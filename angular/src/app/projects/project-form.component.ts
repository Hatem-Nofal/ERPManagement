import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ProjectApiService } from './project-api.service';

@Component({ selector: 'app-project-form', standalone: true, imports: [FormsModule, RouterLink], templateUrl: './project-form.component.html', changeDetection: ChangeDetectionStrategy.OnPush })
export class ProjectFormComponent {
  private readonly api = inject(ProjectApiService); private readonly router = inject(Router); private readonly route = inject(ActivatedRoute);
  model = { code: '', name: '', description: '', startDate: '', plannedEndDate: '', projectManagerId: '', priority: 2, notes: '' };
  saving = false; id = this.route.snapshot.paramMap.get('id');
  constructor() { if (this.id) this.api.get(this.id).subscribe(p => this.model = { code: p.code, name: p.name, description: '', startDate: p.startDate.slice(0, 10), plannedEndDate: p.plannedEndDate.slice(0, 10), projectManagerId: p.projectManagerId, priority: p.priority, notes: '' }); }
  save() { this.saving = true; const request = this.id ? this.api.update(this.id, this.model) : this.api.create(this.model); request.subscribe({ next: () => this.router.navigateByUrl('/projects'), error: () => this.saving = false }); }
}
