import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  OnDestroy,
  computed,
  inject,
} from '@angular/core';
import {
  ASSET_STATUSES,
  getAssetStatusClass,
  getAssetStatusLabel,
  type AssetStatus,
} from '../../../core/models/asset';
import { AssetService } from '../../../core/services/asset.service';
import { AssetStatusMenuService } from '../../../core/services/asset-status-menu.service';

@Component({
  selector: 'app-asset-status-menu',
  templateUrl: './asset-status-menu.html',
  styleUrl: './asset-status-menu.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    '(document:click)': 'onDocumentClick($event)',
    '(document:keydown)': 'onDocumentKeydown($event)',
  },
})
export class AssetStatusMenuComponent implements OnDestroy {
  protected readonly menu = inject(AssetStatusMenuService);
  private readonly assets = inject(AssetService);
  private readonly elementRef = inject<ElementRef<HTMLElement>>(ElementRef);

  protected readonly statuses = ASSET_STATUSES;
  protected readonly statusClassFor = getAssetStatusClass;
  protected readonly statusLabelFor = getAssetStatusLabel;

  protected readonly currentStatus = computed<AssetStatus>(() => {
    const state = this.menu.state();
    return state ? (this.assets.getAsset(state.assetId)?.status ?? 'New') : 'New';
  });

  constructor() {
    document.addEventListener('scroll', this.onDocumentScroll, true);
    window.addEventListener('resize', this.onViewportResize);
  }

  ngOnDestroy(): void {
    document.removeEventListener('scroll', this.onDocumentScroll, true);
    window.removeEventListener('resize', this.onViewportResize);
  }

  protected selectStatus(status: AssetStatus): void {
    void this.menu.selectStatus(status);
  }

  protected onDocumentClick(event: MouseEvent): void {
    if (!this.menu.state()) {
      return;
    }

    const target = event.target;
    if (target instanceof Node && !this.elementRef.nativeElement.contains(target)) {
      this.menu.close();
    }
  }

  protected onDocumentKeydown(event: KeyboardEvent): void {
    if (event.key === 'Escape' && this.menu.state()) {
      this.menu.close(true);
    }
  }

  private readonly onDocumentScroll = (event: Event): void => {
    if (!this.menu.state()) {
      return;
    }

    const target = event.target;
    if (target instanceof Node && this.elementRef.nativeElement.contains(target)) {
      return;
    }

    this.menu.close();
  };

  private readonly onViewportResize = (): void => {
    if (this.menu.state()) {
      this.menu.close();
    }
  };
}
