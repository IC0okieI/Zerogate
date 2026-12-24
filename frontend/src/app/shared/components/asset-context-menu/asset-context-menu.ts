import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  OnDestroy,
  effect,
  inject,
  signal,
  viewChild,
} from '@angular/core';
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
  private readonly fileInput = viewChild.required<ElementRef<HTMLInputElement>>('fileInput');
  private readonly folderNameInput = viewChild<ElementRef<HTMLInputElement>>('folderNameInput');
  protected readonly creatingFolder = signal(false);
  protected readonly folderName = signal('');

  constructor() {
    document.addEventListener('scroll', this.onDocumentScroll, true);
    window.addEventListener('resize', this.onViewportResize);

    effect(() => {
      if (!this.menu.state()) {
        this.creatingFolder.set(false);
        this.folderName.set('');
      }
    });
  }

  ngOnDestroy(): void {
    document.removeEventListener('scroll', this.onDocumentScroll, true);
    window.removeEventListener('resize', this.onViewportResize);
  }

  protected deleteAsset(): void {
    void this.menu.deleteAsset();
  }

  protected startCreateFolder(): void {
    this.creatingFolder.set(true);
    this.folderName.set('');
    setTimeout(() => this.folderNameInput()?.nativeElement.focus());
  }

  protected onFolderNameInput(event: Event): void {
    this.folderName.set((event.target as HTMLInputElement).value);
  }

  protected async submitCreateFolder(event: Event): Promise<void> {
    event.preventDefault();
    const name = this.folderName().trim();
    if (name.length === 0) {
      return;
    }

    await this.menu.createFolder(name);
  }

  protected openFilePicker(): void {
    if (this.menu.isUploading()) {
      return;
    }

    this.fileInput().nativeElement.click();
  }

  protected async onFilesSelected(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const files = input.files ? Array.from(input.files) : [];
    input.value = '';

    if (files.length === 0) {
      return;
    }

    await this.menu.uploadFiles(files);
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
