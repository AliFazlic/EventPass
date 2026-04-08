import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { BehaviorSubject } from 'rxjs';
import { AnalyticsData } from '../models/analytics.model';
import { UserService } from './user-service';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AnalyticsService {
  private hubConnection: signalR.HubConnection | null = null;
  private analyticsSubject = new BehaviorSubject<AnalyticsData | null>(null);
  analytics$ = this.analyticsSubject.asObservable();

  constructor(private userService: UserService) {}

  startConnection(): void {
    if (
      this.hubConnection &&
      (this.hubConnection.state === signalR.HubConnectionState.Connected ||
        this.hubConnection.state === signalR.HubConnectionState.Connecting ||
        this.hubConnection.state === signalR.HubConnectionState.Reconnecting)
    ) {
      return;
    }

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.apiUrl}/hubs/analytics`, {
        accessTokenFactory: () => this.userService.getToken()
      })
      .withAutomaticReconnect()
      .build();

    this.hubConnection.off('ReceiveAnalytics');
    this.hubConnection.on('ReceiveAnalytics', (data: AnalyticsData) => {
      this.analyticsSubject.next(data);
    });

    this.hubConnection.start().catch(() => {
      // handled by global UX / retry strategy
    });
  }

  stopConnection(): void {
    if (!this.hubConnection) {
      return;
    }

    this.hubConnection.off('ReceiveAnalytics');
    this.hubConnection.stop().catch(() => {
      // handled by global UX / retry strategy
    });
    this.hubConnection = null;
  }
}
