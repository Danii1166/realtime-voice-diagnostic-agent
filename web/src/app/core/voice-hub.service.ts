import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject } from 'rxjs';
import { environment } from '../../environments/environment';
import { PhotoAnalysisResult, SessionSnapshot, UtteranceResult } from './models';

@Injectable({ providedIn: 'root' })
export class VoiceHubService {
  private connection?: signalR.HubConnection;

  readonly sessionSnapshot$ = new Subject<SessionSnapshot>();
  readonly utteranceResult$ = new Subject<UtteranceResult>();
  readonly photoAnalysis$ = new Subject<PhotoAnalysisResult>();
  readonly connectionState$ = new Subject<string>();

  async connect(sessionId: string): Promise<void> {
    await this.disconnect();

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.apiBaseUrl}/hubs/voice`)
      .withAutomaticReconnect()
      .build();

    this.connection.on('sessionSnapshot', (snapshot: SessionSnapshot) => {
      this.sessionSnapshot$.next(snapshot);
    });
    this.connection.on('utteranceResult', (result: UtteranceResult) => {
      this.utteranceResult$.next(result);
    });
    this.connection.on('photoAnalysis', (result: PhotoAnalysisResult) => {
      this.photoAnalysis$.next(result);
    });

    this.connection.onreconnecting(() => this.connectionState$.next('reconnecting'));
    this.connection.onreconnected(() => this.connectionState$.next('connected'));
    this.connection.onclose(() => this.connectionState$.next('disconnected'));

    await this.connection.start();
    this.connectionState$.next('connected');
    await this.connection.invoke('JoinSession', sessionId);
  }

  async sendUtterance(sessionId: string, text: string): Promise<void> {
    if (!this.connection) {
      throw new Error('SignalR connection is not established.');
    }
    await this.connection.invoke('SendUtterance', sessionId, text);
  }

  async disconnect(): Promise<void> {
    if (this.connection) {
      await this.connection.stop();
      this.connection = undefined;
      this.connectionState$.next('disconnected');
    }
  }
}
