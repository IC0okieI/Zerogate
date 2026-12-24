import { Injectable, WritableSignal, inject, signal } from '@angular/core';
import type {
  AssetApiDto,
  AssetDto,
  AssetNode,
  AssetStatus,
  AssetStatusFilter,
} from '../models/asset';
import { normalizeAssetDto, toAssetStatusApiValue } from '../models/asset';
import type { BackendResult } from '../models/backendResult';
import { BackendService } from './backend.service';

@Injectable({
  providedIn: 'root',
})
export class AssetService {
  private readonly backend = inject(BackendService);

  private readonly nodes = new Map<string, WritableSignal<AssetNode>>();
  private readonly children = new Map<string, WritableSignal<readonly string[]>>();
  private readonly pendingFolderLoads = new Map<string, Promise<void>>();
  private readonly folderRequestVersions = new Map<string, number>();

  private readonly _rootIds = signal<readonly string[]>([]);
  private readonly _listAssets = signal<readonly AssetDto[]>([]);
  private readonly _rootLoading = signal(false);
  private readonly _rootError = signal<string | null>(null);
  private readonly _loaded = signal(false);
  private readonly _listLoading = signal(false);
  private readonly _listError = signal<string | null>(null);
  private readonly _listLoaded = signal(false);
  private readonly _projectId = signal<string | null>(null);
  private readonly _dataVersion = signal(0);
  private readonly _uploading = signal(false);
  private readonly _uploadError = signal<string | null>(null);

  private activeProjectId: string | null = null;
  private requestVersion = 0;

  readonly rootIds = this._rootIds.asReadonly();
  readonly listAssets = this._listAssets.asReadonly();
  readonly rootLoading = this._rootLoading.asReadonly();
  readonly rootError = this._rootError.asReadonly();
  readonly loaded = this._loaded.asReadonly();
  readonly listLoading = this._listLoading.asReadonly();
  readonly listError = this._listError.asReadonly();
  readonly listLoaded = this._listLoaded.asReadonly();
  readonly projectId = this._projectId.asReadonly();
  readonly dataVersion = this._dataVersion.asReadonly();
  readonly uploading = this._uploading.asReadonly();
  readonly uploadError = this._uploadError.asReadonly();

  async openWorkspace(projectId: string): Promise<void> {
    this.clearState();
    this.activeProjectId = projectId;
    this._projectId.set(projectId);
    await this.loadRoot(projectId);
  }

  async refreshRoot(): Promise<void> {
    const projectId = this.activeProjectId;
    if (!projectId) {
      return;
    }

    this.clearState();
    this.activeProjectId = projectId;
    this._projectId.set(projectId);
    await this.loadRoot(projectId);
  }

  async ensureListLoaded(): Promise<void> {
    if (this._listLoaded() || this._listLoading()) {
      return;
    }

    await this.loadList();
  }

  async loadList(): Promise<void> {
    const projectId = this.activeProjectId;
    if (!projectId || this._listLoading()) {
      return;
    }

    const version = this.requestVersion;
    this._listLoading.set(true);
    this._listError.set(null);

    const result = await this.backend.get<AssetApiDto[]>(`projects/${projectId}/assets`);
    if (version !== this.requestVersion) {
      return;
    }

    this._listLoading.set(false);

    if (!result.success || !result.data) {
      this._listError.set(result.error ?? 'Could not load assets.');
      return;
    }

    this._listAssets.set(
      this.sortListAssets(result.data.filter((asset) => !asset.isDirectory).map(normalizeAssetDto)),
    );
    this._listLoaded.set(true);
  }

  async getDownloadUrl(assetId: string): Promise<BackendResult<string>> {
    const projectId = this.activeProjectId;
    if (!projectId) {
      return { success: false, error: 'Asset is no longer available.' };
    }

    return this.backend.get<string>(`projects/${projectId}/assets/${assetId}/download-url`);
  }

  async updateAssetStatus(
    assetId: string,
    status: AssetStatus,
  ): Promise<BackendResult<AssetApiDto>> {
    const projectId = this.activeProjectId;
    const asset = this.getAsset(assetId);

    if (!projectId || !asset) {
      return { success: false, error: 'Asset is no longer available.' };
    }

    if (asset.status === status) {
      return { success: true };
    }

    const result = await this.backend.put<AssetApiDto>(`projects/${projectId}/assets/${assetId}`, {
      status: toAssetStatusApiValue(status),
    });

    if (result.success && result.data) {
      this.upsertAsset(result.data);
    }

    return result;
  }

  async uploadFiles(parentFolderId: string | null, files: readonly File[]): Promise<BackendResult<void>> {
    const projectId = this.activeProjectId;
    if (!projectId) {
      return { success: false, error: 'Project is no longer available.' };
    }

    if (files.length === 0) {
      return { success: true };
    }

    if (this._uploading()) {
      return { success: false, error: 'An upload is already in progress.' };
    }

    this._uploading.set(true);
    this._uploadError.set(null);

    try {
      const failures: string[] = [];
      const uploadResults = await Promise.all(
      files.map((file) => this.uploadFile(projectId, parentFolderId, file)),
    );

    const uploadedFiles: File[] = [];
    files.forEach((file, index) => {
      const result = uploadResults[index];
      if (result.success) {
        uploadedFiles.push(file);
      } else {
        failures.push(`${file.name}: ${result.error ?? 'Upload failed.'}`);
      }
    });

    if (uploadedFiles.length > 0) {
      const createResults = await Promise.all(
        uploadedFiles.map((file) => this.createUploadedAsset(projectId, parentFolderId, file)),
      );

      uploadedFiles.forEach((file, index) => {
        const result = createResults[index];
        if (!result.success) {
          failures.push(`${file.name}: ${result.error ?? 'Could not create asset.'}`);
        }
      });
    }

      if (failures.length > 0) {
        const error = failures.join(' ');
        this._uploadError.set(error);
        return { success: false, error };
      }

      return { success: true };
    } finally {
      this._uploading.set(false);
    }
  }

  private async uploadFile(
    projectId: string,
    parentFolderId: string | null,
    file: File,
  ): Promise<BackendResult<void>> {
    const nameQuery = `name=${encodeURIComponent(file.name)}`;
    const query = parentFolderId
      ? `parentFolderId=${encodeURIComponent(parentFolderId)}&${nameQuery}`
      : nameQuery;
    const uploadUrlResult = await this.backend.get<string>(
      `projects/${projectId}/assets/upload-url?${query}`,
    );

    if (!uploadUrlResult.success || !uploadUrlResult.data) {
      return {
        success: false,
        error: uploadUrlResult.error ?? 'Could not create an upload link.',
      };
    }

    try {
      const response = await fetch(uploadUrlResult.data, {
        method: 'POST',
        body: file,
        headers: file.type ? { 'Content-Type': file.type } : undefined,
      });

      if (!response.ok) {
        return { success: false, error: `Upload failed with status ${response.status}.` };
      }
    } catch {
      return { success: false, error: 'Upload failed.' };
    }

    return { success: true };
  }

  private async createUploadedAsset(
    projectId: string,
    parentFolderId: string | null,
    file: File,
  ): Promise<BackendResult<AssetApiDto>> {
    const createResult = await this.backend.post<AssetApiDto>(
      `projects/${projectId}/assets`,
      { parentFolderId, name: file.name, isFolder: false },
    );

    if (createResult.success && createResult.data) {
      this.upsertAsset(createResult.data);
    }

    return createResult;
  }

  async createFolder(
    parentFolderId: string | null,
    name: string,
  ): Promise<BackendResult<AssetApiDto>> {
    const projectId = this.activeProjectId;
    if (!projectId) {
      return { success: false, error: 'Project is no longer available.' };
    }

    const result = await this.backend.post<AssetApiDto>(`projects/${projectId}/assets`, {
      parentFolderId,
      name,
      isFolder: true,
    });

    if (result.success && result.data) {
      this.upsertAsset(result.data);
    }

    return result;
  }

  async deleteAsset(assetId: string): Promise<BackendResult<AssetApiDto>> {
    const projectId = this.activeProjectId;
    const asset = this.getAsset(assetId);

    if (!projectId || !asset) {
      return { success: false, error: 'Asset is no longer available.' };
    }

    const result = await this.backend.delete<AssetApiDto>(
      `projects/${projectId}/assets/${assetId}`,
    );

    if (result.success && this.activeProjectId === projectId) {
      this.removeAsset(assetId);
    }

    return result;
  }

  getNode(assetId: string): AssetNode | undefined {
    return this.nodes.get(assetId)?.();
  }

  getAsset(assetId: string): AssetDto | undefined {
    return this.nodes.get(assetId)?.() ?? this._listAssets().find((asset) => asset.id === assetId);
  }

  getFilteredListAssets(statusFilter: AssetStatusFilter, query: string): readonly AssetDto[] {
    const normalizedQuery = query.trim().toLowerCase();

    return this._listAssets().filter((asset) => {
      const statusMatches = statusFilter === 'all' || asset.status === statusFilter;
      const queryMatches = !normalizedQuery || asset.name.toLowerCase().includes(normalizedQuery);

      return statusMatches && queryMatches;
    });
  }

  getVisibleChildIds(
    parentId: string | null,
    statusFilter: AssetStatusFilter,
    query: string,
  ): readonly string[] {
    const childIds = this.getRawChildIds(parentId);
    const normalizedQuery = query.trim().toLowerCase();

    if (statusFilter === 'all' && !normalizedQuery) {
      return childIds;
    }

    const visited = new Set<string>();
    return childIds.filter((childId) =>
      this.isNodeVisible(childId, statusFilter, normalizedQuery, visited),
    );
  }

  upsertAsset(dto: AssetApiDto): void {
    if (dto.projectId !== this.activeProjectId) {
      return;
    }

    const asset = normalizeAssetDto(dto);
    const listChanged = this.syncListAsset(asset);
    const existingSignal = this.nodes.get(asset.id);
    const existing = existingSignal?.();

    if (!existing && !this.canStoreChildrenFor(asset.parentId)) {
      if (listChanged) {
        this.bumpDataVersion();
      }
      return;
    }

    if (
      existing &&
      existing.parentId !== asset.parentId &&
      !this.canStoreChildrenFor(asset.parentId)
    ) {
      this.detachChild(existing.parentId, asset.id);
      this.removeSubtree(asset.id);
      this.bumpDataVersion();
      return;
    }

    const previousParentId = existing ? existing.parentId : null;

    this.syncNode(asset);

    if (existing && previousParentId !== asset.parentId) {
      this.detachChild(previousParentId, asset.id);
    }

    if (!existing || previousParentId !== asset.parentId) {
      this.attachChild(asset.parentId, asset.id);
    } else {
      this.resortParent(asset.parentId);
    }

    this.bumpDataVersion();
  }

  removeAsset(assetId: string): void {
    const nodeSignal = this.nodes.get(assetId);
    const subtreeIds = this.collectSubtreeIds(assetId);
    const listHadAsset = this._listAssets().some(
      (asset) =>
        subtreeIds.has(asset.id) || (asset.parentId !== null && subtreeIds.has(asset.parentId)),
    );

    if (nodeSignal) {
      const node = nodeSignal();
      this.detachChild(node.parentId, assetId);
      this.removeSubtree(assetId);
    }

    if (listHadAsset) {
      this._listAssets.set(
        this._listAssets().filter(
          (asset) =>
            !subtreeIds.has(asset.id) &&
            (asset.parentId === null || !subtreeIds.has(asset.parentId)),
        ),
      );
    }

    if (nodeSignal || listHadAsset) {
      this.bumpDataVersion();
    }
  }

  toggleFolder(folderId: string): void {
    const nodeSignal = this.nodes.get(folderId);
    if (!nodeSignal) {
      return;
    }

    const node = nodeSignal();
    if (!node.isDirectory) {
      return;
    }

    if (node.isExpanded) {
      this.collapseFolder(folderId, nodeSignal);
      return;
    }

    nodeSignal.update((current) => ({ ...current, isExpanded: true }));

    if (!node.childrenLoaded && !node.isLoading) {
      void this.loadFolder(folderId);
    }
  }

  retryFolder(folderId: string): void {
    const nodeSignal = this.nodes.get(folderId);
    if (!nodeSignal) {
      return;
    }

    nodeSignal.update((current) => ({
      ...current,
      childrenLoaded: false,
      childrenError: null,
      isLoading: false,
    }));
    void this.loadFolder(folderId);
  }

  async refreshFolder(folderId: string): Promise<void> {
    const nodeSignal = this.nodes.get(folderId);
    const projectId = this.activeProjectId;

    if (!nodeSignal || !projectId) {
      return;
    }

    this.invalidateFolderRequest(folderId);
    this.clearDescendants(folderId);
    nodeSignal.update((current) => ({
      ...current,
      childrenLoaded: false,
      childrenError: null,
      isLoading: false,
    }));

    if (nodeSignal().isExpanded) {
      await this.loadFolder(folderId);
    }
  }

  moveAsset(assetId: string, newParentId: string | null): void {
    const nodeSignal = this.nodes.get(assetId);
    if (!nodeSignal) {
      return;
    }

    const node = nodeSignal();
    if (node.parentId === newParentId) {
      return;
    }

    if (!this.canStoreChildrenFor(newParentId)) {
      this.detachChild(node.parentId, assetId);
      this.removeSubtree(assetId);
      this.bumpDataVersion();
      return;
    }

    this.detachChild(node.parentId, assetId);
    nodeSignal.update((current) => ({ ...current, parentId: newParentId }));
    this.attachChild(newParentId, assetId);
    this.bumpDataVersion();
  }

  replaceFolderChildren(folderId: string | null, dtos: readonly AssetApiDto[]): void {
    if (folderId === null) {
      this.replaceChildren(null, dtos);
      return;
    }

    const nodeSignal = this.nodes.get(folderId);
    const node = nodeSignal?.();

    if (!nodeSignal || !node?.isDirectory || !node.isExpanded || !node.childrenLoaded) {
      return;
    }

    this.invalidateFolderRequest(folderId);
    this.replaceChildren(folderId, dtos);
    nodeSignal.update((current) => ({
      ...current,
      childrenLoaded: true,
      isLoading: false,
      childrenError: null,
    }));
  }

  expandVisibleBranches(statusFilter: AssetStatusFilter, query: string): void {
    const normalizedQuery = query.trim().toLowerCase();

    if (statusFilter === 'all' && !normalizedQuery) {
      return;
    }

    const visited = new Set<string>();

    const walk = (parentId: string | null): void => {
      for (const childId of this.getRawChildIds(parentId)) {
        if (visited.has(childId)) {
          continue;
        }

        visited.add(childId);
        const nodeSignal = this.nodes.get(childId);
        if (!nodeSignal) {
          continue;
        }

        const node = nodeSignal();
        if (!node.isDirectory) {
          continue;
        }

        const hasVisibleChild = this.getRawChildIds(node.id).some((grandChildId) =>
          this.isNodeVisible(grandChildId, statusFilter, normalizedQuery, new Set()),
        );

        if (!node.isExpanded && hasVisibleChild) {
          nodeSignal.update((current) => ({ ...current, isExpanded: true }));
        }

        walk(node.id);
      }
    };

    walk(null);
  }

  private async loadRoot(projectId: string): Promise<void> {
    const version = this.requestVersion;
    this._rootLoading.set(true);
    this._rootError.set(null);

    const result = await this.backend.get<AssetApiDto[]>(`projects/${projectId}/assets/root/list`);
    if (version !== this.requestVersion) {
      return;
    }

    this._rootLoading.set(false);

    if (!result.success || !result.data) {
      this._rootError.set(result.error ?? 'Could not load assets.');
      return;
    }

    this.replaceChildren(null, result.data);
    this._loaded.set(true);
  }

  private async loadFolder(folderId: string): Promise<void> {
    const nodeSignal = this.nodes.get(folderId);
    const projectId = this.activeProjectId;

    if (!nodeSignal || !projectId || !nodeSignal().isExpanded || nodeSignal().childrenLoaded) {
      return;
    }

    const pending = this.pendingFolderLoads.get(folderId);
    if (pending) {
      return pending;
    }

    nodeSignal.update((current) => ({
      ...current,
      isLoading: true,
      childrenError: null,
    }));

    const version = this.requestVersion;
    const token = this.nextFolderRequestVersion(folderId);
    const promise = this.fetchFolder(projectId, folderId, version, token);
    this.pendingFolderLoads.set(folderId, promise);
    await promise;
  }

  private async fetchFolder(
    projectId: string,
    folderId: string,
    version: number,
    token: number,
  ): Promise<void> {
    try {
      const result = await this.backend.get<AssetApiDto[]>(
        `projects/${projectId}/assets/folder/${folderId}/list`,
      );

      if (!this.isFolderRequestCurrent(folderId, version, token)) {
        return;
      }

      const nodeSignal = this.nodes.get(folderId);
      if (!nodeSignal) {
        return;
      }

      if (!result.success || !result.data) {
        nodeSignal.update((current) => ({
          ...current,
          isLoading: false,
          childrenError: result.error ?? 'Could not load folder.',
        }));
        return;
      }

      this.replaceChildren(folderId, result.data);
      nodeSignal.update((current) => ({
        ...current,
        isLoading: false,
        childrenLoaded: true,
        childrenError: null,
      }));
    } catch {
      if (!this.isFolderRequestCurrent(folderId, version, token)) {
        return;
      }

      this.nodes.get(folderId)?.update((current) => ({
        ...current,
        isLoading: false,
        childrenError: 'Could not load folder.',
      }));
    } finally {
      if (this.isFolderRequestCurrent(folderId, version, token)) {
        this.pendingFolderLoads.delete(folderId);
      }
    }
  }

  private replaceChildren(parentId: string | null, dtos: readonly AssetApiDto[]): void {
    const normalized = dtos.map((dto) => ({
      ...normalizeAssetDto(dto),
      parentId,
    }));

    const newIds = new Set(normalized.map((asset) => asset.id));
    const previousIds = this.getRawChildIds(parentId);

    for (const oldId of previousIds) {
      if (!newIds.has(oldId)) {
        this.removeSubtree(oldId);
      }
    }

    for (const asset of normalized) {
      const existing = this.nodes.get(asset.id)?.();
      if (existing && existing.parentId !== parentId) {
        this.detachChild(existing.parentId, asset.id);
      }
      this.syncNode(asset);
    }

    const childList = this.getWritableChildList(parentId, true);
    childList?.set(this.sortChildIds(normalized.map((asset) => asset.id)));
    this.bumpDataVersion();
  }

  private syncNode(asset: AssetDto): WritableSignal<AssetNode> {
    let nodeSignal = this.nodes.get(asset.id);

    if (!nodeSignal) {
      nodeSignal = signal<AssetNode>({
        ...asset,
        childrenLoaded: false,
        isLoading: false,
        isExpanded: false,
        childrenError: null,
      });
      this.nodes.set(asset.id, nodeSignal);
    } else {
      nodeSignal.update((current) => ({
        ...current,
        ...asset,
        childrenLoaded: asset.isDirectory ? current.childrenLoaded : false,
        isLoading: asset.isDirectory ? current.isLoading : false,
        isExpanded: asset.isDirectory ? current.isExpanded : false,
        childrenError: asset.isDirectory ? current.childrenError : null,
      }));
    }

    if (asset.isDirectory && !this.children.has(asset.id)) {
      this.children.set(asset.id, signal<readonly string[]>([]));
    }

    if (!asset.isDirectory) {
      this.children.delete(asset.id);
    }

    return nodeSignal;
  }

  private collapseFolder(folderId: string, nodeSignal: WritableSignal<AssetNode>): void {
    this.invalidateFolderRequest(folderId);
    this.clearDescendants(folderId);
    nodeSignal.update((current) => ({
      ...current,
      isExpanded: false,
      childrenLoaded: false,
      isLoading: false,
      childrenError: null,
    }));
  }

  private clearDescendants(folderId: string): void {
    const childList = this.children.get(folderId);
    const childIds = childList?.() ?? [];

    for (const childId of childIds) {
      this.removeSubtree(childId);
    }

    childList?.set([]);
  }

  private canStoreChildrenFor(parentId: string | null): boolean {
    if (parentId === null) {
      return true;
    }

    const parent = this.nodes.get(parentId)?.();
    return !!parent && parent.isDirectory && parent.isExpanded && parent.childrenLoaded;
  }

  private nextFolderRequestVersion(folderId: string): number {
    const next = (this.folderRequestVersions.get(folderId) ?? 0) + 1;
    this.folderRequestVersions.set(folderId, next);
    return next;
  }

  private invalidateFolderRequest(folderId: string): void {
    this.nextFolderRequestVersion(folderId);
    this.pendingFolderLoads.delete(folderId);
  }

  private isFolderRequestCurrent(folderId: string, requestVersion: number, token: number): boolean {
    return (
      requestVersion === this.requestVersion && this.folderRequestVersions.get(folderId) === token
    );
  }

  private removeSubtree(assetId: string): void {
    const childIds = this.children.get(assetId)?.() ?? [];

    for (const childId of childIds) {
      this.removeSubtree(childId);
    }

    this.invalidateFolderRequest(assetId);
    this.children.delete(assetId);
    this.nodes.delete(assetId);
  }

  private attachChild(parentId: string | null, assetId: string): void {
    if (!this.canStoreChildrenFor(parentId)) {
      return;
    }

    const childList = this.getWritableChildList(parentId, true);
    if (!childList) {
      return;
    }

    const ids = childList();
    if (ids.includes(assetId)) {
      return;
    }

    childList.set(this.sortChildIds([...ids, assetId]));
  }

  private detachChild(parentId: string | null, assetId: string): void {
    const childList = this.getWritableChildList(parentId, false);
    if (!childList) {
      return;
    }

    const ids = childList();
    if (!ids.includes(assetId)) {
      return;
    }

    childList.set(ids.filter((id) => id !== assetId));
  }

  private resortParent(parentId: string | null): void {
    const childList = this.getWritableChildList(parentId, false);
    if (!childList) {
      return;
    }

    childList.set(this.sortChildIds(childList()));
  }

  private getRawChildIds(parentId: string | null): readonly string[] {
    if (parentId === null) {
      return this._rootIds();
    }

    return this.children.get(parentId)?.() ?? [];
  }

  private getWritableChildList(
    parentId: string | null,
    createForExistingFolder: boolean,
  ): WritableSignal<readonly string[]> | undefined {
    if (parentId === null) {
      return this._rootIds;
    }

    let childList = this.children.get(parentId);

    if (!childList && createForExistingFolder && this.nodes.get(parentId)?.().isDirectory) {
      childList = signal<readonly string[]>([]);
      this.children.set(parentId, childList);
    }

    return childList;
  }

  private sortChildIds(ids: readonly string[]): string[] {
    return [...ids].sort((leftId, rightId) => {
      const left = this.nodes.get(leftId)?.();
      const right = this.nodes.get(rightId)?.();

      if (!left || !right) {
        return 0;
      }

      if (left.isDirectory !== right.isDirectory) {
        return left.isDirectory ? -1 : 1;
      }

      const nameComparison = left.name.localeCompare(right.name, undefined, {
        sensitivity: 'base',
        numeric: true,
      });

      return nameComparison || left.id.localeCompare(right.id);
    });
  }

  private isNodeVisible(
    assetId: string,
    statusFilter: AssetStatusFilter,
    query: string,
    visited: Set<string>,
  ): boolean {
    if (visited.has(assetId)) {
      return false;
    }

    visited.add(assetId);
    const node = this.nodes.get(assetId)?.();
    if (!node) {
      return false;
    }

    const queryMatches = !query || node.name.toLowerCase().includes(query);

    if (!node.isDirectory) {
      const statusMatches = statusFilter === 'all' || node.status === statusFilter;
      return statusMatches && queryMatches;
    }

    if (query && queryMatches && statusFilter === 'all') {
      return true;
    }

    if (!query && statusFilter !== 'all' && !node.childrenLoaded) {
      return true;
    }

    return this.getRawChildIds(node.id).some((childId) =>
      this.isNodeVisible(childId, statusFilter, query, visited),
    );
  }

  private syncListAsset(asset: AssetDto): boolean {
    if (!this._listLoaded()) {
      return false;
    }

    const current = this._listAssets();
    const exists = current.some((item) => item.id === asset.id);

    if (asset.isDirectory) {
      if (!exists) {
        return false;
      }

      this._listAssets.set(current.filter((item) => item.id !== asset.id));
      return true;
    }

    const next = exists
      ? current.map((item) => (item.id === asset.id ? asset : item))
      : [...current, asset];
    this._listAssets.set(this.sortListAssets(next));
    return true;
  }

  private sortListAssets(assets: readonly AssetDto[]): AssetDto[] {
    return [...assets].sort((left, right) => {
      const nameComparison = left.name.localeCompare(right.name, undefined, {
        sensitivity: 'base',
        numeric: true,
      });

      return nameComparison || left.id.localeCompare(right.id);
    });
  }

  private collectSubtreeIds(assetId: string, ids = new Set<string>()): Set<string> {
    ids.add(assetId);

    for (const childId of this.children.get(assetId)?.() ?? []) {
      this.collectSubtreeIds(childId, ids);
    }

    return ids;
  }

  private clearState(): void {
    this.requestVersion++;
    this.activeProjectId = null;
    this.pendingFolderLoads.clear();
    this.folderRequestVersions.clear();
    this.nodes.clear();
    this.children.clear();
    this._rootIds.set([]);
    this._listAssets.set([]);
    this._rootLoading.set(false);
    this._rootError.set(null);
    this._loaded.set(false);
    this._listLoading.set(false);
    this._listError.set(null);
    this._listLoaded.set(false);
    this._projectId.set(null);
    this.bumpDataVersion();
  }

  private bumpDataVersion(): void {
    this._dataVersion.update((version) => version + 1);
  }
}
