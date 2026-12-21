import { ChangeDetectionStrategy, Component, ElementRef, OnDestroy, inject } from '@angular/core';
import { AssetContextMenuService } from '../../../core/services/asset-context-menu.service';

@Component({
  selector: 'app-asset-context-menu',
  templateUrl: './asset-context-menu.html',
  styleUrl: './asset-context-menu.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    '(document:click)': 'onDocumentClick($event)',
    '(document:contextmenu)': 'onDocumentContextmenu($event)',
    '(document:keydown)': 'onDocumentKeydown($event)',
  },
})
export class AssetContextMenuComponent implements OnDestroy {
  protected readonly menu = inject(AssetContextMenuService);
  private readonly elementRef = inject<ElementRef<HTMLElement>>(ElementRef);

  constructor() {
    document.addEventListener('scroll', this.onDocumentScroll, true);
    window.addEventListener('resize', this.onViewportResize);
  }

  ngOnDestroy(): void {
    document.removeEventListener('scroll', this.onDocumentScroll, true);
    window.removeEventListener('resize', this.onViewportResize);
  }

  protected deleteAsset(): void {
    void this.menu.deleteAsset();
  }

  protected onDocumentClick(event: MouseEvent): void {
    this.closeIfOutside(event.target);
  }

  protected onDocumentContextmenu(event: MouseEvent): void {
    this.closeIfOutside(event.target);
  }

  protected onDocumentKeydown(event: KeyboardEvent): void {
    if (event.key === 'Escape' && this.menu.state()) {
      this.menu.close();
    }
  }

  private closeIfOutside(target: EventTarget | null): void {
    if (!this.menu.state()) {
      return;
    }

    if (target instanceof Node && !this.elementRef.nativeElement.contains(target)) {
      this.menu.close();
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
