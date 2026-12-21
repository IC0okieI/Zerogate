import { Injectable, signal } from '@angular/core';
import type { AssetStatusFilter } from '../../core/models/asset';

export type { AssetStatusFilter } from '../../core/models/asset';
export type AssetViewMode = 'tree' | 'list';

@Injectable()
export class WorkspaceFiltersService {
  private readonly _statusFilter = signal<AssetStatusFilter>('all');
  private readonly _viewMode = signal<AssetViewMode>('tree');
  private readonly _searchQuery = signal('');

  readonly statusFilter = this._statusFilter.asReadonly();
  readonly viewMode = this._viewMode.asReadonly();
  readonly searchQuery = this._searchQuery.asReadonly();

  setStatusFilter(status: AssetStatusFilter): void {
    this._statusFilter.set(status);
  }

  setViewMode(viewMode: AssetViewMode): void {
    this._viewMode.set(viewMode);
  }

  setSearchQuery(query: string): void {
    this._searchQuery.set(query);
  }
}
