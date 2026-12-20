import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Placeholder } from '../../../shared/components/placeholder/placeholder';
import { WorkspaceFiltersService } from '../workspace-filters.service';

@Component({
  selector: 'app-filesystem',
  imports: [Placeholder],
  templateUrl: './filesystem.html',
  styleUrl: './filesystem.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FilesystemComponent {
  readonly filters = inject(WorkspaceFiltersService);
}
