import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { AssetApiDto } from '../models/asset';
import { Observable, Subject } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class SignalRService {
  private hubConnection!: signalR.HubConnection;

  // internal event emitter
  private assetAddedSubject: Subject<AssetApiDto> = new Subject<AssetApiDto>();
  private assetUpdatedSubject: Subject<AssetApiDto> = new Subject<AssetApiDto>();
  private assetRemovedSubject: Subject<string> = new Subject<string>();

  // public observable
  public assetAdded$: Observable<AssetApiDto> = this.assetAddedSubject.asObservable();
  public assetUpdated$: Observable<AssetApiDto> = this.assetUpdatedSubject.asObservable();
  public assetRemoved$: Observable<string> = this.assetRemovedSubject.asObservable();

  startConnection() {
    if (this.hubConnection && this.hubConnection.state === signalR.HubConnectionState.Connected) {
      console.log('SignalR connection already established');
      return;
    }

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(environment.hubUrl, { withCredentials: true })
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .then(() => {
        console.log('SignalR connection started');
        this.registerListeners();
      })
      .catch((err) => console.error('Error while starting SignalR connection: ' + err));
  }

  private registerListeners() {
    this.hubConnection.on('/assets/add', (asset: AssetApiDto) => {
      console.log('Asset added:', asset);
      this.assetAddedSubject.next(asset);
    });

    this.hubConnection.on('/assets/batch-add', (assets: AssetApiDto[]) => {
      console.log('Assets batch added:', assets);
      assets.forEach((asset) => this.assetAddedSubject.next(asset));
    });

    this.hubConnection.on('/assets/update', (asset: AssetApiDto) => {
      console.log('Asset updated:', asset);
      this.assetUpdatedSubject.next(asset);
    });

    this.hubConnection.on('/assets/remove', (payload: AssetApiDto | string) => {
      const assetId = typeof payload === 'string' ? payload : payload.id;
      console.log('Asset removed:', assetId);
      this.assetRemovedSubject.next(assetId);
    });
  }
}
