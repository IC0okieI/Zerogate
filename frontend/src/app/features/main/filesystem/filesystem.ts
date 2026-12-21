import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  computed,
  effect,
  inject,
  untracked,
} from '@angular/core';
import { DatePipe } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { AssetService } from '../../../core/services/asset.service';
import { ProjectService } from '../../../core/services/project.service';
import { SignalRService } from '../../../core/services/signalr-service';
import { getAssetStatusClass, getAssetStatusLabel } from '../../../core/models/asset';
import { WorkspaceFiltersService } from '../workspace-filters.service';
import { AssetIconComponent } from './asset-icon/asset-icon';
import { AssetTreeNodeComponent } from './asset-tree-node/asset-tree-node';

@Component({
  selector: 'app-filesystem',
  imports: [AssetIconComponent, AssetTreeNodeComponent, DatePipe, RouterLink],
  templateUrl: './filesystem.html',
  styleUrl: './filesystem.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FilesystemComponent implements OnInit {
  protected readonly filters = inject(WorkspaceFiltersService);
  protected readonly assets = inject(AssetService);

  private readonly projectService = inject(ProjectService);
  private readonly signalR = inject(SignalRService);

  protected readonly currentProject = this.projectService.currentSelectedProject;
  protected readonly visibleRootIds = computed(() =>
    this.assets.getVisibleChildIds(null, this.filters.statusFilter(), this.filters.searchQuery()),
  );
  protected readonly listNodes = computed(() =>
    this.assets.getFlatListNodes(this.filters.statusFilter(), this.filters.searchQuery()),
  );
  protected readonly hasActiveFilters = computed(
    () => this.filters.statusFilter() !== 'all' || this.filters.searchQuery().trim().length > 0,
  );
  protected readonly statusClassFor = getAssetStatusClass;
  protected readonly statusLabelFor = getAssetStatusLabel;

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
  }

  ngOnInit(): void {
    if (this.currentProject) {
      void this.assets.openWorkspace(this.currentProject.id);
    }
  }

  retryRoot(): void {
    void this.assets.refreshRoot();
  }
}
