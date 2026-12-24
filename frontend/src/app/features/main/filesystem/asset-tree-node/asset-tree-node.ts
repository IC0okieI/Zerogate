import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { AssetContextMenuService } from '../../../../core/services/asset-context-menu.service';
import { AssetService } from '../../../../core/services/asset.service';
import { WorkspaceFiltersService } from '../../workspace-filters.service';
import { getDroppedFiles, hasDraggedFiles } from '../../../../core/utils/dragged-files';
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

  protected readonly isDragOver = signal(false);

  onDragOver(event: DragEvent): void {
    if (!hasDraggedFiles(event)) {
      return;
    }

    // Non-folder rows let the event bubble to the root drop zone.
    if (!this.node()?.isDirectory) {
      return;
    }

    // Stop the parent handler so the root drop zone does not take the files.
    event.preventDefault();
    event.stopPropagation();
    if (event.dataTransfer) {
      event.dataTransfer.dropEffect = 'copy';
    }
    this.isDragOver.set(true);
  }

  onDragLeave(event: DragEvent): void {
    const row = event.currentTarget as HTMLElement | null;
    const related = event.relatedTarget;
    if (row && related instanceof Node && row.contains(related)) {
      return;
    }

    this.isDragOver.set(false);
  }

  onDrop(event: DragEvent): void {
    if (!hasDraggedFiles(event)) {
      return;
    }

    // Non-folder rows let the event bubble to the root drop zone.
    const node = this.node();
    if (!node?.isDirectory) {
      return;
    }

    event.preventDefault();
    event.stopPropagation();
    this.isDragOver.set(false);

    if (this.assets.uploading()) {
      return;
    }

    const files = getDroppedFiles(event);
    if (files.length === 0) {
      return;
    }

    void this.assets.uploadFiles(node.id, files);
  }
}
