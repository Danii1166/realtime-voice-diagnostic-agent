import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  AppointmentSlot,
  PhotoAnalysisResult,
  SessionSnapshot,
  UtteranceResult
} from './models';

@Injectable({ providedIn: 'root' })
export class DiagnosticApiService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiBaseUrl;

  startSession(callerLabel: string, applianceHint: string): Observable<SessionSnapshot> {
    return this.http.post<SessionSnapshot>(`${this.base}/api/sessions`, {
      callerLabel,
      applianceHint
    });
  }

  getSession(sessionId: string): Observable<SessionSnapshot> {
    return this.http.get<SessionSnapshot>(`${this.base}/api/sessions/${sessionId}`);
  }

  sendMessage(sessionId: string, text: string): Observable<UtteranceResult> {
    return this.http.post<UtteranceResult>(`${this.base}/api/sessions/${sessionId}/messages`, { text });
  }

  getSlots(): Observable<AppointmentSlot[]> {
    return this.http.get<AppointmentSlot[]>(`${this.base}/api/appointments/slots`);
  }

  bookSlot(sessionId: string, slotId: string, notes?: string): Observable<AppointmentSlot> {
    return this.http.post<AppointmentSlot>(`${this.base}/api/sessions/${sessionId}/appointments`, {
      slotId,
      notes
    });
  }

  analyzePhoto(sessionId: string, imageBase64: string, fileName?: string): Observable<PhotoAnalysisResult> {
    return this.http.post<PhotoAnalysisResult>(`${this.base}/api/sessions/${sessionId}/photos`, {
      imageBase64,
      fileName
    });
  }
}
