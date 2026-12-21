import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { AssetContextMenuService } from '../../../../core/services/asset-context-menu.service';
import { AssetService } from '../../../../core/services/asset.service';
import { WorkspaceFiltersService } from '../../workspace-filters.service';
import { AssetDownloadButtonComponent } from '../asset-download-button/asset-download-button';
import { AssetIconComponent } from '../asset-icon/asset-icon';
import { AssetStatusDropdownComponent } from '../asset-status-dropdown/asset-status-dropdown';

@Component({
  selector: 'app-asset-tree-node',
  imports: [
    AssetDownloadButtonComponent,
    AssetIconComponent,
    AssetStatusDropdownComponent,
    DatePipe,
  ],
  templateUrl: './asset-tree-node.html',
  styleUrl: './asset-tree-node.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AssetTreeNodeComponent {
  readonly assetId = input.required<string>();
  readonly depth = input(0);

  private readonly assets = inject(AssetService);
  private readonly contextMenu = inject(AssetContextMenuService);
  protected readonly filters = inject(WorkspaceFiltersService);

  protected readonly node = computed(() => this.assets.getNode(this.assetId()));
  protected readonly visibleChildIds = computed(() => {
    const node = this.node();
    if (!node?.isDirectory) {
      return [];
    }

    return this.assets.getVisibleChildIds(
      node.id,
      this.filters.statusFilter(),
      this.filters.searchQuery(),
    );
  });
  protected readonly emptyFolderMessage = computed(() => {
    const hasFilters =
      this.filters.statusFilter() !== 'all' || this.filters.searchQuery().trim().length > 0;
    return hasFilters ? 'No matching assets' : 'Empty folder';
  });

  toggle(): void {
    this.assets.toggleFolder(this.assetId());
  }

  retry(): void {
    this.assets.retryFolder(this.assetId());
  }

  openContextMenu(event: MouseEvent): void {
    event.preventDefault();
    event.stopPropagation();
    this.contextMenu.open(this.assetId(), event.clientX, event.clientY);
  }
}
