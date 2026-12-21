import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AssetContextMenuComponent } from './shared/components/asset-context-menu/asset-context-menu';
import { AssetStatusMenuComponent } from './shared/components/asset-status-menu/asset-status-menu';

@Component({
  imports: [AssetContextMenuComponent, AssetStatusMenuComponent, RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('Zerogate');
}
