import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { AssetService } from '../../../../core/services/asset.service';

@Component({
  selector: 'app-asset-download-button',
  templateUrl: './asset-download-button.html',
  styleUrl: './asset-download-button.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AssetDownloadButtonComponent {
  readonly assetId = input.required<string>();

  private readonly assets = inject(AssetService);

  protected readonly isDownloading = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly fileName = computed(
    () => this.assets.getAsset(this.assetId())?.name ?? 'asset',
  );
  protected readonly buttonTitle = computed(() => {
    const error = this.error();
    return error ? `Download failed: ${error}` : `Download ${this.fileName()}`;
  });

  protected async download(event: MouseEvent): Promise<void> {
    event.stopPropagation();

    if (this.isDownloading()) {
      return;
    }

    this.isDownloading.set(true);
    this.error.set(null);

    try {
      const result = await this.assets.getDownloadUrl(this.assetId());
      if (!result.success || !result.data) {
        this.error.set(result.error ?? 'Could not create a download link.');
        return;
      }

      await this.downloadBlob(result.data, this.fileName());
    } catch {
      this.error.set('Could not download the file.');
    } finally {
      this.isDownloading.set(false);
    }
  }

  private async downloadBlob(url: string, fileName: string): Promise<void> {
    const response = await fetch(url);
    if (!response.ok) {
      throw new Error(`Download request failed with status ${response.status}.`);
    }

    const objectUrl = URL.createObjectURL(await response.blob());

    try {
      const anchor = document.createElement('a');
      anchor.href = objectUrl;
      anchor.download = fileName;
      anchor.rel = 'noopener';
      anchor.style.display = 'none';
      document.body.appendChild(anchor);
      anchor.click();
      anchor.remove();
    } finally {
      setTimeout(() => URL.revokeObjectURL(objectUrl), 0);
    }
  }
}
