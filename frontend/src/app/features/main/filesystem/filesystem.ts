import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  computed,
  effect,
  inject,
  signal,
  untracked,
} from '@angular/core';
import { DatePipe } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { AssetContextMenuService } from '../../../core/services/asset-context-menu.service';
import { AssetService } from '../../../core/services/asset.service';
import { ProjectService } from '../../../core/services/project.service';
import { SignalRService } from '../../../core/services/signalr-service';
import { WorkspaceFiltersService } from '../workspace-filters.service';
import { getDroppedFiles, hasDraggedFiles } from '../../../core/utils/dragged-files';
import { AssetDownloadButtonComponent } from './asset-download-button/asset-download-button';
import { AssetIconComponent } from './asset-icon/asset-icon';
import { AssetStatusDropdownComponent } from './asset-status-dropdown/asset-status-dropdown';
import { AssetTreeNodeComponent } from './asset-tree-node/asset-tree-node';

@Component({
  selector: 'app-filesystem',
  imports: [
    AssetDownloadButtonComponent,
    AssetIconComponent,
    AssetStatusDropdownComponent,
    AssetTreeNodeComponent,
    DatePipe,
    RouterLink,
  ],
  templateUrl: './filesystem.html',
  styleUrl: './filesystem.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FilesystemComponent implements OnInit {
  protected readonly filters = inject(WorkspaceFiltersService);
  protected readonly assets = inject(AssetService);

  private readonly projectService = inject(ProjectService);
  private readonly signalR = inject(SignalRService);
  private readonly contextMenu = inject(AssetContextMenuService);

  protected readonly currentProject = this.projectService.currentSelectedProject;
  protected readonly visibleRootIds = computed(() =>
    this.assets.getVisibleChildIds(null, this.filters.statusFilter(), this.filters.searchQuery()),
  );
  protected readonly listNodes = computed(() =>
    this.assets.getFilteredListAssets(this.filters.statusFilter(), this.filters.searchQuery()),
  );
  protected readonly hasActiveFilters = computed(
    () => this.filters.statusFilter() !== 'all' || this.filters.searchQuery().trim().length > 0,
  );
  protected readonly draggingFiles = signal(false);

  constructor() {
    this.signalR.assetAdded$.pipe(takeUntilDestroyed()).subscribe((asset) => {
      this.assets.upsertAsset(asset);
    });
    this.signalR.assetUpdated$.pipe(takeUntilDestroyed()).subscribe((asset) => {
      this.assets.upsertAsset(asset);
    });
    this.signalR.assetRemoved$.pipe(takeUntilDestroyed()).subscribe((assetId) => {
      this.assets.removeAsset(assetId);
    });

    effect(() => {
      const statusFilter = this.filters.statusFilter();
      const query = this.filters.searchQuery();
      this.assets.dataVersion();

      untracked(() => this.assets.expandVisibleBranches(statusFilter, query));
    });

    effect(() => {
      const viewMode = this.filters.viewMode();
      const projectId = this.assets.projectId();

      if (viewMode === 'list' && projectId) {
        untracked(() => void this.assets.ensureListLoaded());
      }
    });
  }

  ngOnInit(): void {
    if (this.currentProject) {
      void this.assets.openWorkspace(this.currentProject.id);
    }
  }

  retryRoot(): void {
    void this.assets.refreshRoot();
  }

  retryList(): void {
    void this.assets.loadList();
  }

  openContextMenu(event: MouseEvent, assetId: string): void {
    event.preventDefault();
    event.stopPropagation();
    this.contextMenu.open(assetId, event.clientX, event.clientY);
  }

  onDragOver(event: DragEvent): void {
    if (!hasDraggedFiles(event)) {
      return;
    }

    event.preventDefault();
    if (event.dataTransfer) {
      event.dataTransfer.dropEffect = 'copy';
    }
    this.draggingFiles.set(true);
  }

  onDragLeave(event: DragEvent): void {
    const card = event.currentTarget as HTMLElement | null;
    const related = event.relatedTarget;
    if (card && related instanceof Node && card.contains(related)) {
      return;
    }

    this.draggingFiles.set(false);
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.draggingFiles.set(false);

    if (this.assets.uploading()) {
      return;
    }

    const files = getDroppedFiles(event);
    if (files.length === 0) {
      return;
    }

    void this.assets.uploadFiles(null, files);
  }
}
