import '@angular/compiler';
import { Injector } from '@angular/core';
import { describe, expect, it, vi } from 'vitest';
import type { AssetApiDto } from '../models/asset';
import { BackendService } from './backend.service';
import { AssetService } from './asset.service';

interface BackendListResult {
  success: boolean;
  data?: AssetApiDto[];
  error?: string;
}

interface BackendUpdateResult {
  success: boolean;
  data?: AssetApiDto;
  error?: string;
}

function createAsset(overrides: Partial<AssetApiDto> = {}): AssetApiDto {
  return {
    id: 'asset-1',
    name: 'asset.txt',
    parentId: null,
    isDirectory: false,
    extension: '.txt',
    status: 0,
    statusChangedAt: '2026-01-01T00:00:00Z',
    mimeType: 6,
    projectId: 'project-1',
    ...overrides,
  };
}

function createFolder(id: string, name: string, parentId: string | null = null): AssetApiDto {
  return createAsset({
    id,
    name,
    parentId,
    isDirectory: true,
    extension: '',
    mimeType: 1,
  });
}

function createService(): {
  service: AssetService;
  get: ReturnType<typeof vi.fn>;
  put: ReturnType<typeof vi.fn>;
  deleteRequest: ReturnType<typeof vi.fn>;
} {
  const get = vi.fn<(endpoint: string) => Promise<BackendListResult>>();
  const put = vi.fn<(endpoint: string, body: unknown) => Promise<BackendUpdateResult>>();
  const deleteRequest = vi.fn<(endpoint: string) => Promise<BackendUpdateResult>>();
  const backend = { get, put, delete: deleteRequest } as unknown as BackendService;
  const injector = Injector.create({
    providers: [
      { provide: BackendService, useValue: backend },
      { provide: AssetService, useClass: AssetService },
    ],
  });

  return {
    service: injector.get(AssetService),
    get,
    put,
    deleteRequest,
  };
}

describe('AssetService', () => {
  it('loads root assets and sorts folders before files', async () => {
    const { service, get } = createService();
    get.mockResolvedValue({
      success: true,
      data: [
        createAsset({ id: 'file-b', name: 'zeta.txt', mimeType: 6 }),
        createFolder('folder-b', 'Renders'),
        createFolder('folder-a', 'audio'),
      ],
    });

    await service.openWorkspace('project-1');

    expect(get).toHaveBeenCalledWith('projects/project-1/assets/root/list');
    expect(service.loaded()).toBe(true);
    expect(service.rootIds()).toEqual(['folder-a', 'folder-b', 'file-b']);
  });

  it('clears folder contents on collapse and fetches fresh children on re-expand', async () => {
    const { service, get } = createService();
    get
      .mockResolvedValueOnce({
        success: true,
        data: [createFolder('folder-a', 'audio')],
      })
      .mockResolvedValueOnce({
        success: true,
        data: [
          createAsset({
            id: 'file-a',
            name: 'track.wav',
            parentId: 'folder-a',
            mimeType: 4,
          }),
        ],
      })
      .mockResolvedValueOnce({
        success: true,
        data: [
          createAsset({
            id: 'file-b',
            name: 'track-updated.wav',
            parentId: 'folder-a',
            mimeType: 4,
          }),
        ],
      });

    await service.openWorkspace('project-1');
    service.toggleFolder('folder-a');

    await vi.waitFor(() => {
      expect(service.getNode('folder-a')?.childrenLoaded).toBe(true);
    });

    expect(get).toHaveBeenCalledTimes(2);
    expect(service.getNode('file-a')).toBeDefined();

    service.toggleFolder('folder-a');

    expect(service.getNode('folder-a')?.childrenLoaded).toBe(false);
    expect(service.getNode('folder-a')?.isExpanded).toBe(false);
    expect(service.getNode('file-a')).toBeUndefined();
    expect(service.getVisibleChildIds('folder-a', 'all', '')).toEqual([]);

    service.toggleFolder('folder-a');

    await vi.waitFor(() => {
      expect(service.getNode('folder-a')?.childrenLoaded).toBe(true);
    });

    expect(get).toHaveBeenCalledTimes(3);
    expect(get).toHaveBeenLastCalledWith('projects/project-1/assets/folder/folder-a/list');
    expect(service.getNode('file-a')).toBeUndefined();
    expect(service.getNode('file-b')).toBeDefined();
    expect(service.getVisibleChildIds('folder-a', 'all', '')).toEqual(['file-b']);
  });

  it('clears nested expanded descendants when a parent collapses', async () => {
    const { service, get } = createService();
    get
      .mockResolvedValueOnce({
        success: true,
        data: [createFolder('folder-parent', 'parent')],
      })
      .mockResolvedValueOnce({
        success: true,
        data: [createFolder('folder-child', 'child', 'folder-parent')],
      })
      .mockResolvedValueOnce({
        success: true,
        data: [
          createAsset({
            id: 'file-nested',
            name: 'nested.txt',
            parentId: 'folder-child',
            mimeType: 6,
          }),
        ],
      });

    await service.openWorkspace('project-1');
    service.toggleFolder('folder-parent');

    await vi.waitFor(() => {
      expect(service.getNode('folder-parent')?.childrenLoaded).toBe(true);
    });

    service.toggleFolder('folder-child');

    await vi.waitFor(() => {
      expect(service.getNode('folder-child')?.childrenLoaded).toBe(true);
    });

    expect(service.getNode('file-nested')).toBeDefined();

    service.toggleFolder('folder-parent');

    expect(service.getNode('folder-parent')?.isExpanded).toBe(false);
    expect(service.getNode('folder-parent')?.childrenLoaded).toBe(false);
    expect(service.getNode('folder-child')).toBeUndefined();
    expect(service.getNode('file-nested')).toBeUndefined();
    expect(service.getVisibleChildIds('folder-parent', 'all', '')).toEqual([]);
  });

  it('resets the whole workspace when reopening the workspace', async () => {
    const { service, get } = createService();
    let rootLoads = 0;

    get.mockImplementation((endpoint: string) => {
      if (endpoint.endsWith('root/list')) {
        rootLoads++;
        return Promise.resolve({
          success: true,
          data: [createFolder('folder-a', 'audio')],
        });
      }

      if (endpoint.endsWith('folder/folder-a/list')) {
        return Promise.resolve({
          success: true,
          data: [
            createAsset({
              id: 'file-a',
              name: 'track.wav',
              parentId: 'folder-a',
              mimeType: 4,
            }),
          ],
        });
      }

      return Promise.resolve({ success: false, error: 'Unexpected endpoint' });
    });

    await service.openWorkspace('project-1');
    service.toggleFolder('folder-a');

    await vi.waitFor(() => {
      expect(service.getNode('folder-a')?.childrenLoaded).toBe(true);
    });

    expect(service.getNode('file-a')).toBeDefined();

    await service.openWorkspace('project-1');

    expect(rootLoads).toBe(2);
    expect(service.rootIds()).toEqual(['folder-a']);
    expect(service.getNode('folder-a')?.isExpanded).toBe(false);
    expect(service.getNode('folder-a')?.childrenLoaded).toBe(false);
    expect(service.getNode('file-a')).toBeUndefined();
    expect(service.getVisibleChildIds('folder-a', 'all', '')).toEqual([]);
  });

  it('applies upserts, moves, and removals to visible assets', async () => {
    const { service, get } = createService();

    get.mockImplementation((endpoint: string) => {
      if (endpoint.endsWith('root/list')) {
        return Promise.resolve({
          success: true,
          data: [
            createFolder('folder-a', 'audio'),
            createAsset({ id: 'file-a', name: 'zeta.txt' }),
          ],
        });
      }

      if (endpoint.endsWith('folder/folder-a/list')) {
        return Promise.resolve({ success: true, data: [] });
      }

      return Promise.resolve({ success: false, error: 'Unexpected endpoint' });
    });

    await service.openWorkspace('project-1');
    service.toggleFolder('folder-a');

    await vi.waitFor(() => {
      expect(service.getNode('folder-a')?.childrenLoaded).toBe(true);
    });

    const fileA = service.getNode('file-a');

    service.upsertAsset(createAsset({ id: 'file-new', name: 'beta.txt', mimeType: 6 }));
    const fileNew = service.getNode('file-new');

    expect(fileNew).toBeDefined();
    expect(service.rootIds()).toEqual(['folder-a', 'file-new', 'file-a']);

    service.upsertAsset({
      ...createAsset({ id: 'file-a', name: 'alpha.txt', mimeType: 6 }),
      status: 2,
    });

    expect(service.getNode('file-a')?.status).toBe('Imported');
    expect(service.getNode('file-a')).not.toBe(fileA);
    expect(service.getNode('file-new')).toBe(fileNew);
    expect(service.rootIds()).toEqual(['folder-a', 'file-a', 'file-new']);

    service.moveAsset('file-new', 'folder-a');

    expect(service.rootIds()).toEqual(['folder-a', 'file-a']);
    expect(service.getVisibleChildIds('folder-a', 'all', '')).toEqual(['file-new']);

    service.removeAsset('folder-a');

    expect(service.rootIds()).toEqual(['file-a']);
    expect(service.getNode('file-new')).toBeUndefined();
  });

  it('does not cache updates for collapsed folders', async () => {
    const { service, get } = createService();
    get.mockResolvedValue({
      success: true,
      data: [createFolder('folder-a', 'audio'), createAsset({ id: 'file-a', name: 'zeta.txt' })],
    });

    await service.openWorkspace('project-1');

    service.upsertAsset(
      createAsset({
        id: 'hidden-file',
        name: 'hidden.txt',
        parentId: 'folder-a',
      }),
    );

    expect(service.getNode('hidden-file')).toBeUndefined();
    expect(service.getVisibleChildIds('folder-a', 'all', '')).toEqual([]);

    service.moveAsset('file-a', 'folder-a');

    expect(service.getNode('file-a')).toBeUndefined();
    expect(service.rootIds()).toEqual(['folder-a']);
    expect(service.getVisibleChildIds('folder-a', 'all', '')).toEqual([]);
  });

  it('ignores realtime assets from other projects', async () => {
    const { service, get } = createService();
    get.mockResolvedValue({
      success: true,
      data: [createAsset({ id: 'file-a', name: 'zeta.txt' })],
    });

    await service.openWorkspace('project-1');

    service.upsertAsset(
      createAsset({
        id: 'other-project-file',
        name: 'other.txt',
        projectId: 'project-2',
      }),
    );

    expect(service.getNode('other-project-file')).toBeUndefined();
    expect(service.rootIds()).toEqual(['file-a']);
  });

  it('ignores a folder response that resolves after the folder was collapsed', async () => {
    const { service, get } = createService();
    let resolveOldRequest!: (value: BackendListResult) => void;
    let folderRequests = 0;

    get.mockImplementation((endpoint: string) => {
      if (endpoint.endsWith('root/list')) {
        return Promise.resolve({
          success: true,
          data: [createFolder('folder-a', 'audio')],
        });
      }

      folderRequests++;
      if (folderRequests === 1) {
        return new Promise((resolve) => {
          resolveOldRequest = resolve;
        });
      }

      return Promise.resolve({
        success: true,
        data: [
          createAsset({
            id: 'new-file',
            name: 'new.txt',
            parentId: 'folder-a',
            mimeType: 6,
          }),
        ],
      });
    });

    await service.openWorkspace('project-1');
    service.toggleFolder('folder-a');
    service.toggleFolder('folder-a');
    service.toggleFolder('folder-a');

    await vi.waitFor(() => {
      expect(service.getNode('folder-a')?.childrenLoaded).toBe(true);
    });

    expect(service.getNode('new-file')).toBeDefined();

    resolveOldRequest({
      success: true,
      data: [
        createAsset({
          id: 'old-file',
          name: 'old.txt',
          parentId: 'folder-a',
          mimeType: 6,
        }),
      ],
    });
    await Promise.resolve();
    await Promise.resolve();

    expect(service.getNode('old-file')).toBeUndefined();
    expect(service.getNode('new-file')).toBeDefined();
  });

  it('updates asset status and applies the returned asset', async () => {
    const { service, get, put } = createService();
    get.mockResolvedValue({
      success: true,
      data: [createAsset({ id: 'file-a', name: 'zeta.txt', status: 0 })],
    });
    put.mockResolvedValue({
      success: true,
      data: createAsset({
        id: 'file-a',
        name: 'zeta.txt',
        status: 2,
        statusChangedAt: '2026-02-01T12:00:00Z',
      }),
    });

    await service.openWorkspace('project-1');
    const result = await service.updateAssetStatus('file-a', 'Imported');

    expect(put).toHaveBeenCalledWith('projects/project-1/assets/file-a', { status: 2 });
    expect(result.success).toBe(true);
    expect(service.getNode('file-a')?.status).toBe('Imported');
    expect(service.getNode('file-a')?.statusChangedAt).toBe('2026-02-01T12:00:00Z');
  });

  it('keeps the current status when the update fails', async () => {
    const { service, get, put } = createService();
    get.mockResolvedValue({
      success: true,
      data: [createAsset({ id: 'file-a', name: 'zeta.txt', status: 0 })],
    });
    put.mockResolvedValue({ success: false, error: 'Forbidden' });

    await service.openWorkspace('project-1');
    const result = await service.updateAssetStatus('file-a', 'Rejected');

    expect(result).toEqual({ success: false, error: 'Forbidden' });
    expect(service.getNode('file-a')?.status).toBe('New');
  });

  it('deletes an asset and removes its subtree', async () => {
    const { service, get, deleteRequest } = createService();
    get.mockImplementation((endpoint: string) => {
      if (endpoint.endsWith('root/list')) {
        return Promise.resolve({
          success: true,
          data: [
            createFolder('folder-a', 'audio'),
            createAsset({ id: 'file-b', name: 'beta.txt' }),
          ],
        });
      }

      if (endpoint.endsWith('folder/folder-a/list')) {
        return Promise.resolve({
          success: true,
          data: [
            createAsset({
              id: 'file-a',
              name: 'alpha.txt',
              parentId: 'folder-a',
            }),
          ],
        });
      }

      return Promise.resolve({ success: false, error: 'Unexpected endpoint' });
    });
    deleteRequest.mockResolvedValue({
      success: true,
      data: createFolder('folder-a', 'audio'),
    });

    await service.openWorkspace('project-1');
    service.toggleFolder('folder-a');

    await vi.waitFor(() => {
      expect(service.getNode('folder-a')?.childrenLoaded).toBe(true);
    });

    expect(service.getNode('file-a')).toBeDefined();

    const result = await service.deleteAsset('folder-a');

    expect(deleteRequest).toHaveBeenCalledWith('projects/project-1/assets/folder-a');
    expect(result.success).toBe(true);
    expect(service.getNode('folder-a')).toBeUndefined();
    expect(service.getNode('file-a')).toBeUndefined();
    expect(service.rootIds()).toEqual(['file-b']);
  });

  it('keeps the asset when deletion fails', async () => {
    const { service, get, deleteRequest } = createService();
    get.mockResolvedValue({
      success: true,
      data: [createAsset({ id: 'file-a', name: 'alpha.txt' })],
    });
    deleteRequest.mockResolvedValue({ success: false, error: 'Forbidden' });

    await service.openWorkspace('project-1');
    const result = await service.deleteAsset('file-a');

    expect(result).toEqual({ success: false, error: 'Forbidden' });
    expect(service.getNode('file-a')).toBeDefined();
    expect(service.rootIds()).toEqual(['file-a']);
  });

  it('loads the list view from the all project assets endpoint', async () => {
    const { service, get } = createService();
    get.mockImplementation((endpoint: string) => {
      if (endpoint.endsWith('root/list')) {
        return Promise.resolve({
          success: true,
          data: [createFolder('folder-a', 'audio')],
        });
      }

      if (endpoint === 'projects/project-1/assets') {
        return Promise.resolve({
          success: true,
          data: [
            createAsset({ id: 'file-b', name: 'zeta.txt', status: 2 }),
            createFolder('folder-b', 'renders', 'folder-a'),
            createAsset({ id: 'file-a', name: 'alpha.txt', parentId: 'folder-a' }),
          ],
        });
      }

      return Promise.resolve({ success: false, error: 'Unexpected endpoint' });
    });

    await service.openWorkspace('project-1');
    await service.ensureListLoaded();

    expect(get).toHaveBeenCalledWith('projects/project-1/assets');
    expect(service.listLoaded()).toBe(true);
    expect(service.listAssets().map((asset) => asset.id)).toEqual(['file-a', 'file-b']);
    expect(service.getFilteredListAssets('Imported', '').map((asset) => asset.id)).toEqual([
      'file-b',
    ]);
    expect(service.getFilteredListAssets('all', 'alpha').map((asset) => asset.id)).toEqual([
      'file-a',
    ]);
  });

  it('requests a presigned download url for an asset', async () => {
    const { service, get } = createService();
    get.mockImplementation((endpoint: string) => {
      if (endpoint.endsWith('root/list')) {
        return Promise.resolve({
          success: true,
          data: [createAsset({ id: 'file-a', name: 'alpha.txt' })],
        });
      }

      if (endpoint === 'projects/project-1/assets/file-a/download-url') {
        return Promise.resolve({
          success: true,
          data: 'https://storage.example/download/file-a',
        });
      }

      return Promise.resolve({ success: false, error: 'Unexpected endpoint' });
    });

    await service.openWorkspace('project-1');
    const result = await service.getDownloadUrl('file-a');

    expect(get).toHaveBeenLastCalledWith('projects/project-1/assets/file-a/download-url');
    expect(result).toEqual({
      success: true,
      data: 'https://storage.example/download/file-a',
    });
  });

  it('updates and deletes list assets that are not loaded in the tree', async () => {
    const { service, get, put, deleteRequest } = createService();
    get.mockImplementation((endpoint: string) => {
      if (endpoint.endsWith('root/list')) {
        return Promise.resolve({
          success: true,
          data: [createFolder('folder-a', 'audio')],
        });
      }

      if (endpoint === 'projects/project-1/assets') {
        return Promise.resolve({
          success: true,
          data: [
            createAsset({
              id: 'file-hidden',
              name: 'hidden.txt',
              parentId: 'folder-a',
              status: 0,
            }),
          ],
        });
      }

      return Promise.resolve({ success: false, error: 'Unexpected endpoint' });
    });
    put.mockResolvedValue({
      success: true,
      data: createAsset({
        id: 'file-hidden',
        name: 'hidden.txt',
        parentId: 'folder-a',
        status: 2,
      }),
    });
    deleteRequest.mockResolvedValue({
      success: true,
      data: createAsset({
        id: 'file-hidden',
        name: 'hidden.txt',
        parentId: 'folder-a',
      }),
    });

    await service.openWorkspace('project-1');
    await service.ensureListLoaded();

    expect(service.getNode('file-hidden')).toBeUndefined();
    expect(service.getAsset('file-hidden')?.status).toBe('New');

    const updateResult = await service.updateAssetStatus('file-hidden', 'Imported');

    expect(put).toHaveBeenCalledWith('projects/project-1/assets/file-hidden', { status: 2 });
    expect(updateResult.success).toBe(true);
    expect(service.getAsset('file-hidden')?.status).toBe('Imported');

    const deleteResult = await service.deleteAsset('file-hidden');

    expect(deleteRequest).toHaveBeenCalledWith('projects/project-1/assets/file-hidden');
    expect(deleteResult.success).toBe(true);
    expect(service.getAsset('file-hidden')).toBeUndefined();
    expect(service.listAssets()).toEqual([]);
  });

  it('ignores stale project responses', async () => {
    const { service, get } = createService();
    let resolveFirst!: (value: BackendListResult) => void;
    let resolveSecond!: (value: BackendListResult) => void;

    get.mockImplementation((endpoint: string) => {
      if (endpoint.includes('project-1')) {
        return new Promise((resolve) => {
          resolveFirst = resolve;
        });
      }

      return new Promise((resolve) => {
        resolveSecond = resolve;
      });
    });

    const firstLoad = service.openWorkspace('project-1');
    const secondLoad = service.openWorkspace('project-2');

    resolveSecond({
      success: true,
      data: [createAsset({ id: 'project-2-file', name: 'two.txt' })],
    });
    await secondLoad;

    resolveFirst({
      success: true,
      data: [createAsset({ id: 'project-1-file', name: 'one.txt' })],
    });
    await firstLoad;

    expect(service.rootIds()).toEqual(['project-2-file']);
    expect(service.getNode('project-1-file')).toBeUndefined();
  });
});
