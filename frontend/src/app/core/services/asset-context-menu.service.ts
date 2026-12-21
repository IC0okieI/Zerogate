import { Injectable, inject, signal } from '@angular/core';
import { AssetService } from './asset.service';
import { AssetStatusMenuService } from './asset-status-menu.service';

export interface AssetContextMenuPosition {
  left: number;
  top: number;
  maxHeight: number;
}

export interface AssetContextMenuState {
  assetId: string;
  position: AssetContextMenuPosition;
}

const MENU_WIDTH = 184;
const MENU_HEIGHT_ESTIMATE = 92;
const VIEWPORT_MARGIN = 8;

@Injectable({
  providedIn: 'root',
})
export class AssetContextMenuService {
  private readonly assets = inject(AssetService);
  private readonly statusMenu = inject(AssetStatusMenuService);

  private readonly _state = signal<AssetContextMenuState | null>(null);
  private readonly _isDeleting = signal(false);
  private readonly _isUploading = signal(false);
  private readonly _error = signal<string | null>(null);

  readonly state = this._state.asReadonly();
  readonly isDeleting = this._isDeleting.asReadonly();
  readonly isUploading = this._isUploading.asReadonly();
  readonly error = this._error.asReadonly();

  open(assetId: string, clientX: number, clientY: number): void {
    if (this._isDeleting() || this._isUploading()) {
      return;
    }

    this.statusMenu.close();
    this._error.set(null);
    this._state.set({
      assetId,
      position: this.getPosition(clientX, clientY),
    });
  }

  close(): void {
    if (this._isUploading()) {
      return;
    }

    this._state.set(null);
    this._error.set(null);
  }

  isFolder(assetId: string): boolean {
    return this.assets.getAsset(assetId)?.isDirectory === true;
  }

  async uploadFiles(files: readonly File[]): Promise<void> {
    const state = this._state();
    if (!state || this._isUploading() || files.length === 0) {
      return;
    }

    if (!this.isFolder(state.assetId)) {
      return;
    }

    this._isUploading.set(true);
    this._error.set(null);

    const result = await this.assets.uploadFiles(state.assetId, files);
    this._isUploading.set(false);

    if (!result.success) {
      this._error.set(result.error ?? 'Could not upload the files.');
      return;
    }

    this.close();
  }

  async deleteAsset(): Promise<void> {
    const state = this._state();
    if (!state || this._isDeleting() || this._isUploading()) {
      return;
    }

    this._isDeleting.set(true);
    this._error.set(null);

    const result = await this.assets.deleteAsset(state.assetId);
    this._isDeleting.set(false);

    if (!result.success) {
      this._error.set(result.error ?? 'Could not delete the asset.');
      return;
    }

    this.close();
  }

  private getPosition(clientX: number, clientY: number): AssetContextMenuPosition {
    const viewportWidth = window.innerWidth;
    const viewportHeight = window.innerHeight;
    const maxLeft = Math.max(VIEWPORT_MARGIN, viewportWidth - MENU_WIDTH - VIEWPORT_MARGIN);
    const maxTop = Math.max(
      VIEWPORT_MARGIN,
      viewportHeight - MENU_HEIGHT_ESTIMATE - VIEWPORT_MARGIN,
    );
    const left = Math.min(Math.max(clientX, VIEWPORT_MARGIN), maxLeft);
    const top = Math.min(Math.max(clientY, VIEWPORT_MARGIN), maxTop);

    return {
      left,
      top,
      maxHeight: Math.max(0, viewportHeight - top - VIEWPORT_MARGIN),
    };
  }
}
