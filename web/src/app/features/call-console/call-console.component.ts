import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SessionStateService } from '../../core/session-state.service';

@Component({
  selector: 'app-call-console',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './call-console.component.html',
  styleUrl: './call-console.component.scss'
})
export class CallConsoleComponent {
  readonly state = inject(SessionStateService);

  callerLabel = 'Alex Morgan';
  applianceHint = 'washer';
  utterance = '';
  readonly appliances = ['washer', 'fridge', 'dishwasher'];

  readonly samples = signal([
    'My washer will not spin on the final cycle',
    'The refrigerator is warm and not cooling',
    'Dishwasher has standing water and is not draining',
    'That fixed it, all good now'
  ]);

  startCall(): void {
    void this.state.startCall(this.callerLabel, this.applianceHint);
  }

  send(): void {
    const text = this.utterance.trim();
    if (!text) {
      return;
    }
    this.utterance = '';
    void this.state.sendUtterance(text);
  }

  useSample(sample: string): void {
    this.utterance = sample;
  }

  stateLabel(value: string | number | undefined): string {
    if (typeof value === 'number') {
      return ['Ringing', 'InProgress', 'Resolved', 'Escalated'][value] ?? String(value);
    }
    return value ?? '—';
  }
}
