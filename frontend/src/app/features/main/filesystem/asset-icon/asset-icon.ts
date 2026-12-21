import { ChangeDetectionStrategy, Component, input, computed } from '@angular/core';
import type { AssetMimeType } from '../../../../core/models/asset';

type AssetIconType = 'folder' | 'image' | 'model' | 'audio' | 'video' | 'prefab' | 'file';

@Component({
  selector: 'app-asset-icon',
  imports: [],
  templateUrl: './asset-icon.html',
  styleUrl: './asset-icon.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    'aria-hidden': 'true',
  },
})
export class AssetIconComponent {
  readonly mimeType = input.required<AssetMimeType>();
  readonly extension = input('');
  readonly isDirectory = input(false);

  protected readonly iconType = computed<AssetIconType>(() => {
    if (this.isDirectory() || this.mimeType() === 'Folder') {
      return 'folder';
    }

    const extension = this.extension().replace(/^\./, '').toLowerCase();
    if (extension === 'prefab') {
      return 'prefab';
    }

    switch (this.mimeType()) {
      case 'Image':
        return 'image';
      case 'Model':
        return 'model';
      case 'Audio':
        return 'audio';
      case 'Video':
        return 'video';
      default:
        return 'file';
    }
  });
}
