import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { AppHeader } from '../../shared/components/header/header';
import { AssetContextMenuService } from '../../core/services/asset-context-menu.service';
import { ProjectService } from '../../core/services/project.service';
import { FilesystemComponent } from './filesystem/filesystem';
import { WorkspaceFiltersService } from './workspace-filters.service';
import type { AssetStatusFilter, AssetViewMode } from './workspace-filters.service';
import { SignalRService } from '../../core/services/signalr-service';

@Component({
  selector: 'app-main-layout-component',
  imports: [AppHeader, FilesystemComponent],
  providers: [WorkspaceFiltersService],
  templateUrl: './main.html',
  styleUrl: './main.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MainLayoutComponent {
  private readonly projectService = inject(ProjectService);
  private readonly contextMenu = inject(AssetContextMenuService);
  readonly filters = inject(WorkspaceFiltersService);

  readonly currentProjectName = this.projectService.currentSelectedProject?.name ?? 'No project selected';

  readonly signalRService = inject(SignalRService);

  constructor() {
    // start signalR connection
    this.signalRService.startConnection();
  }

  onStatusFilterChange(event: Event): void {
    this.filters.setStatusFilter((event.target as HTMLSelectElement).value as AssetStatusFilter);
  }

  setViewMode(viewMode: AssetViewMode): void {
    this.filters.setViewMode(viewMode);
  }

  onSearchInput(event: Event): void {
    this.filters.setSearchQuery((event.target as HTMLInputElement).value);
  }

  openRootContextMenu(event: MouseEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.contextMenu.open(null, event.clientX, event.clientY);
  }
}
