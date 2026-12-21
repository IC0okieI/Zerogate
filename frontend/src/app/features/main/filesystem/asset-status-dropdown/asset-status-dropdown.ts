import {
  ChangeDetectionStrategy,
  Component,
  OnDestroy,
  computed,
  inject,
  input,
} from '@angular/core';
import { getAssetStatusClass, getAssetStatusLabel } from '../../../../core/models/asset';
import { AssetContextMenuService } from '../../../../core/services/asset-context-menu.service';
import { AssetService } from '../../../../core/services/asset.service';
import { AssetStatusMenuService } from '../../../../core/services/asset-status-menu.service';

@Component({
  selector: 'app-asset-status-dropdown',
  templateUrl: './asset-status-dropdown.html',
  styleUrl: './asset-status-dropdown.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AssetStatusDropdownComponent implements OnDestroy {
  readonly assetId = input.required<string>();

  private readonly assets = inject(AssetService);
  private readonly menu = inject(AssetStatusMenuService);
  private readonly contextMenu = inject(AssetContextMenuService);

  protected readonly currentStatus = computed(
    () => this.assets.getAsset(this.assetId())?.status ?? 'New',
  );
  protected readonly currentStatusLabel = computed(() => getAssetStatusLabel(this.currentStatus()));
  protected readonly triggerClass = computed(
    () => `${getAssetStatusClass(this.currentStatus())} status-trigger`,
  );
  protected readonly triggerLabel = computed(
    () => `Status: ${this.currentStatusLabel()}. Click to change status.`,
  );
  protected readonly isOpen = computed(() => this.menu.state()?.assetId === this.assetId());
  protected readonly isSaving = computed(() => this.isOpen() && this.menu.isSaving());

  ngOnDestroy(): void {
    this.menu.closeFor(this.assetId());
  }

  protected toggle(event: MouseEvent): void {
    event.stopPropagation();
    this.contextMenu.close();

    const trigger = event.currentTarget;
    if (trigger instanceof HTMLElement) {
      this.menu.toggle(this.assetId(), trigger);
    }
  }
}
