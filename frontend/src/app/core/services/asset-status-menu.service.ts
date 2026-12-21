import { Injectable, inject, signal } from '@angular/core';
import type { AssetStatus } from '../models/asset';
import { AssetService } from './asset.service';

export interface AssetStatusMenuPosition {
  left: number;
  top: number | null;
  bottom: number | null;
  maxHeight: number;
}

export interface AssetStatusMenuState {
  assetId: string;
  trigger: HTMLElement;
  position: AssetStatusMenuPosition;
}

const MENU_WIDTH = 196;
const MENU_HEIGHT_ESTIMATE = 180;
const VIEWPORT_MARGIN = 8;
const MENU_GAP = 4;

@Injectable({
  providedIn: 'root',
})
export class AssetStatusMenuService {
  private readonly assets = inject(AssetService);

  private readonly _state = signal<AssetStatusMenuState | null>(null);
  private readonly _isSaving = signal(false);
  private readonly _error = signal<string | null>(null);

  readonly state = this._state.asReadonly();
  readonly isSaving = this._isSaving.asReadonly();
  readonly error = this._error.asReadonly();

  toggle(assetId: string, trigger: HTMLElement): void {
    if (this._isSaving()) {
      return;
    }

    if (this._state()?.assetId === assetId) {
      this.close();
      return;
    }

    this.open(assetId, trigger);
  }

  open(assetId: string, trigger: HTMLElement): void {
    if (this._isSaving()) {
      return;
    }

    const rect = trigger.getBoundingClientRect();
    this._error.set(null);
    this._state.set({
      assetId,
      trigger,
      position: this.getPosition(rect),
    });
  }

  close(returnFocus = false): void {
    const state = this._state();
    this._state.set(null);
    this._error.set(null);

    if (returnFocus) {
      const trigger = state?.trigger;
      if (trigger?.isConnected) {
        trigger.focus();
      }
    }
  }

  closeFor(assetId: string): void {
    if (this._state()?.assetId === assetId) {
      this._state.set(null);
      this._error.set(null);
    }
  }

  async selectStatus(status: AssetStatus): Promise<void> {
    const state = this._state();
    if (!state || this._isSaving()) {
      return;
    }

    const asset = this.assets.getAsset(state.assetId);
    if (!asset) {
      this.close();
      return;
    }

    if (asset.status === status) {
      this.close(true);
      return;
    }

    this._isSaving.set(true);
    this._error.set(null);

    const result = await this.assets.updateAssetStatus(state.assetId, status);
    this._isSaving.set(false);

    if (!result.success) {
      this._error.set(result.error ?? 'Could not update the status.');
      return;
    }

    if (this._state()?.assetId === state.assetId) {
      this.close(true);
    }
  }

  private getPosition(rect: DOMRect): AssetStatusMenuPosition {
    const viewportWidth = window.innerWidth;
    const viewportHeight = window.innerHeight;
    const maxLeft = Math.max(VIEWPORT_MARGIN, viewportWidth - MENU_WIDTH - VIEWPORT_MARGIN);
    const left = Math.min(Math.max(rect.right - MENU_WIDTH, VIEWPORT_MARGIN), maxLeft);
    const spaceBelow = viewportHeight - rect.bottom - VIEWPORT_MARGIN - MENU_GAP;
    const spaceAbove = rect.top - VIEWPORT_MARGIN - MENU_GAP;
    const openAbove = spaceBelow < MENU_HEIGHT_ESTIMATE && spaceAbove > spaceBelow;

    if (openAbove) {
      return {
        left,
        top: null,
        bottom: viewportHeight - rect.top + MENU_GAP,
        maxHeight: Math.max(0, spaceAbove),
      };
    }

    return {
      left,
      top: rect.bottom + MENU_GAP,
      bottom: null,
      maxHeight: Math.max(0, spaceBelow),
    };
  }
}
