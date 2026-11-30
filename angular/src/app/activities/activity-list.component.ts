import { ChangeDetectionStrategy, Component } from '@angular/core';
import { LocalizationPipe } from '@abp/ng.core';

@Component({ selector: 'app-activity-list', standalone: true, imports: [LocalizationPipe], templateUrl: './activity-list.component.html', changeDetection: ChangeDetectionStrategy.OnPush })
export class ActivityListComponent {}
