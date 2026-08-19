import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { DiagnosticApiService } from './diagnostic-api.service';
import {
  AppointmentSlot,
  PhotoAnalysisResult,
  SessionSnapshot
} from './models';
import { VoiceHubService } from './voice-hub.service';

@Injectable({ providedIn: 'root' })
export class SessionStateService {
  private readonly api = inject(DiagnosticApiService);
  private readonly hub = inject(VoiceHubService);

  readonly session = signal<SessionSnapshot | null>(null);
  readonly slots = signal<AppointmentSlot[]>([]);
  readonly photoResult = signal<PhotoAnalysisResult | null>(null);
  readonly busy = signal(false);
  readonly error = signal<string | null>(null);
  readonly hubState = signal('idle');

  readonly latestHypothesis = computed(() => {
    const hypotheses = this.session()?.hypotheses ?? [];
    return hypotheses.length ? hypotheses[hypotheses.length - 1] : null;
  });

  constructor() {
    this.hub.sessionSnapshot$.subscribe((snapshot) => this.session.set(snapshot));
    this.hub.photoAnalysis$.subscribe((result) => this.photoResult.set(result));
    this.hub.connectionState$.subscribe((state) => this.hubState.set(state));
  }

  async startCall(callerLabel: string, applianceHint: string): Promise<void> {
    this.busy.set(true);
    this.error.set(null);
    this.photoResult.set(null);
    try {
      const snapshot = await firstValueFrom(this.api.startSession(callerLabel, applianceHint));
      this.session.set(snapshot);
      await this.hub.connect(snapshot.id);
      await this.refreshSlots();
    } catch (err) {
      this.error.set(this.readError(err));
    } finally {
      this.busy.set(false);
    }
  }

  async sendUtterance(text: string): Promise<void> {
    const current = this.session();
    if (!current) {
      return;
    }

    this.busy.set(true);
    this.error.set(null);
    try {
      if (this.hubState() === 'connected') {
        await this.hub.sendUtterance(current.id, text);
      } else {
        await firstValueFrom(this.api.sendMessage(current.id, text));
        const refreshed = await firstValueFrom(this.api.getSession(current.id));
        this.session.set(refreshed);
      }
    } catch (err) {
      this.error.set(this.readError(err));
    } finally {
      this.busy.set(false);
    }
  }

  async refreshSlots(): Promise<void> {
    try {
      const slots = await firstValueFrom(this.api.getSlots());
      this.slots.set(slots);
    } catch (err) {
      this.error.set(this.readError(err));
    }
  }

  async bookSlot(slotId: string, notes?: string): Promise<void> {
    const current = this.session();
    if (!current) {
      return;
    }

    this.busy.set(true);
    this.error.set(null);
    try {
      await firstValueFrom(this.api.bookSlot(current.id, slotId, notes));
      const refreshed = await firstValueFrom(this.api.getSession(current.id));
      this.session.set(refreshed);
      await this.refreshSlots();
    } catch (err) {
      this.error.set(this.readError(err));
    } finally {
      this.busy.set(false);
    }
  }

  async analyzePhoto(imageBase64: string, fileName?: string): Promise<void> {
    const current = this.session();
    if (!current) {
      return;
    }

    this.busy.set(true);
    this.error.set(null);
    try {
      const result = await firstValueFrom(this.api.analyzePhoto(current.id, imageBase64, fileName));
      this.photoResult.set(result);
      const refreshed = await firstValueFrom(this.api.getSession(current.id));
      this.session.set(refreshed);
    } catch (err) {
      this.error.set(this.readError(err));
    } finally {
      this.busy.set(false);
    }
  }

  private readError(err: unknown): string {
    if (typeof err === 'object' && err && 'error' in err) {
      const payload = (err as { error?: { error?: string } | string }).error;
      if (typeof payload === 'string') {
        return payload;
      }
      if (payload && typeof payload === 'object' && payload.error) {
        return payload.error;
      }
    }
    if (err instanceof Error) {
      return err.message;
    }
    return 'Request failed. Confirm the API is running on port 5090.';
  }
}
