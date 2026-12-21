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

function createService(): {
  service: AssetService;
  get: ReturnType<typeof vi.fn>;
} {
  const get = vi.fn<(endpoint: string) => Promise<BackendListResult>>();
  const backend = { get } as unknown as BackendService;
  const injector = Injector.create({
    providers: [
      { provide: BackendService, useValue: backend },
      { provide: AssetService, useClass: AssetService },
    ],
  });

  return {
    service: injector.get(AssetService),
    get,
  };
}

describe('AssetService', () => {
  it('loads root assets and sorts folders before files', async () => {
    const { service, get } = createService();
    get.mockResolvedValue({
      success: true,
      data: [
        createAsset({ id: 'file-b', name: 'zeta.txt', mimeType: 6 }),
        createAsset({
          id: 'folder-b',
          name: 'Renders',
          isDirectory: true,
          mimeType: 1,
        }),
        createAsset({
          id: 'folder-a',
          name: 'audio',
          isDirectory: true,
          mimeType: 1,
        }),
      ],
    });

    await service.ensureProject('project-1');

    expect(get).toHaveBeenCalledWith('projects/project-1/assets/root/list');
    expect(service.loaded()).toBe(true);
    expect(service.rootIds()).toEqual(['folder-a', 'folder-b', 'file-b']);
  });

  it('loads folder children lazily and only once', async () => {
    const { service, get } = createService();
    get
      .mockResolvedValueOnce({
        success: true,
        data: [
          createAsset({
            id: 'folder-a',
            name: 'audio',
            isDirectory: true,
            mimeType: 1,
          }),
        ],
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
      });

    await service.ensureProject('project-1');
    service.toggleFolder('folder-a');

    await vi.waitFor(() => {
      expect(service.getNode('folder-a')?.childrenLoaded).toBe(true);
    });

    expect(get).toHaveBeenCalledTimes(2);
    expect(service.getVisibleChildIds('folder-a', 'all', '')).toEqual(['file-a']);

    service.toggleFolder('folder-a');
    service.toggleFolder('folder-a');

    expect(get).toHaveBeenCalledTimes(2);
  });

  it('applies upserts, moves, and removals to the affected nodes', async () => {
    const { service, get } = createService();
    get.mockResolvedValue({
      success: true,
      data: [
        createAsset({
          id: 'folder-a',
          name: 'audio',
          isDirectory: true,
          mimeType: 1,
        }),
        createAsset({ id: 'file-a', name: 'zeta.txt', mimeType: 6 }),
      ],
    });

    await service.ensureProject('project-1');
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

    const firstLoad = service.ensureProject('project-1');
    const secondLoad = service.ensureProject('project-2');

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
