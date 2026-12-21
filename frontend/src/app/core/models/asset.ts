export type AssetStatus = 'New' | 'ReadyForImport' | 'Imported' | 'Rejected';

export type AssetMimeType =
  'Unknown' | 'Folder' | 'Image' | 'Video' | 'Audio' | 'Model' | 'Textfile';

export type AssetStatusFilter = 'all' | AssetStatus;

export const ASSET_STATUSES: readonly AssetStatus[] = [
  'New',
  'ReadyForImport',
  'Imported',
  'Rejected',
];

export interface AssetApiDto {
  id: string;
  name: string;
  parentId: string | null;
  isDirectory: boolean;
  extension: string;
  status: number | string;
  statusChangedAt: string;
  mimeType: number | string;
  projectId: string;
}

export interface AssetDto {
  id: string;
  name: string;
  parentId: string | null;
  isDirectory: boolean;
  extension: string;
  status: AssetStatus;
  statusChangedAt: string;
  mimeType: AssetMimeType;
  projectId: string;
}

export interface AssetNode extends AssetDto {
  childrenLoaded: boolean;
  isLoading: boolean;
  isExpanded: boolean;
  childrenError: string | null;
}

const STATUS_BY_NUMBER: Record<number, AssetStatus> = {
  0: 'New',
  1: 'ReadyForImport',
  2: 'Imported',
  3: 'Rejected',
};

const STATUS_VALUES: Record<AssetStatus, number> = {
  New: 0,
  ReadyForImport: 1,
  Imported: 2,
  Rejected: 3,
};

const MIME_TYPE_BY_NUMBER: Record<number, AssetMimeType> = {
  0: 'Unknown',
  1: 'Folder',
  2: 'Image',
  3: 'Video',
  4: 'Audio',
  5: 'Model',
  6: 'Textfile',
};

const STATUS_LABELS: Record<AssetStatus, string> = {
  New: 'New',
  ReadyForImport: 'Ready for import',
  Imported: 'Imported',
  Rejected: 'Rejected',
};

const STATUS_CLASS_SUFFIXES: Record<AssetStatus, string> = {
  New: 'new',
  ReadyForImport: 'ready-for-import',
  Imported: 'imported',
  Rejected: 'rejected',
};

const STATUS_KEYS: Record<string, AssetStatus> = {
  new: 'New',
  readyforimport: 'ReadyForImport',
  imported: 'Imported',
  rejected: 'Rejected',
};

const MIME_TYPE_KEYS: Record<string, AssetMimeType> = {
  unknown: 'Unknown',
  folder: 'Folder',
  image: 'Image',
  video: 'Video',
  audio: 'Audio',
  model: 'Model',
  textfile: 'Textfile',
};

export function normalizeAssetDto(dto: AssetApiDto): AssetDto {
  return {
    id: dto.id,
    name: dto.name,
    parentId: dto.parentId,
    isDirectory: dto.isDirectory,
    extension: dto.extension ?? '',
    status: normalizeAssetStatus(dto.status),
    statusChangedAt: dto.statusChangedAt,
    mimeType: normalizeAssetMimeType(dto.mimeType),
    projectId: dto.projectId,
  };
}

export function toAssetStatusApiValue(status: AssetStatus): number {
  return STATUS_VALUES[status];
}

export function normalizeAssetStatus(value: number | string): AssetStatus {
  if (typeof value === 'number') {
    return STATUS_BY_NUMBER[value] ?? 'New';
  }

  return STATUS_KEYS[normalizeEnumKey(value)] ?? 'New';
}

export function normalizeAssetMimeType(value: number | string): AssetMimeType {
  if (typeof value === 'number') {
    return MIME_TYPE_BY_NUMBER[value] ?? 'Unknown';
  }

  return MIME_TYPE_KEYS[normalizeEnumKey(value)] ?? 'Unknown';
}

export function getAssetStatusLabel(status: AssetStatus): string {
  return STATUS_LABELS[status];
}

export function getAssetStatusClass(status: AssetStatus): string {
  return `status-badge status-badge--${STATUS_CLASS_SUFFIXES[status]}`;
}

function normalizeEnumKey(value: string): string {
  return value.replace(/[\s_-]/g, '').toLowerCase();
}
