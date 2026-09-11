import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { SessionStateService } from '../../core/session-state.service';

@Component({
  selector: 'app-hypothesis-panel',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './hypothesis-panel.component.html',
  styleUrl: './hypothesis-panel.component.scss'
})
export class HypothesisPanelComponent {
  readonly state = inject(SessionStateService);
}
