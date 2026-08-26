import { Component, inject } from '@angular/core';
import { CallConsoleComponent } from './features/call-console/call-console.component';
import { HypothesisPanelComponent } from './features/hypothesis-panel/hypothesis-panel.component';
import { PhotoInspectionComponent } from './features/photo-inspection/photo-inspection.component';
import { ScheduleBookingComponent } from './features/schedule-booking/schedule-booking.component';
import { SessionStateService } from './core/session-state.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CallConsoleComponent,
    HypothesisPanelComponent,
    ScheduleBookingComponent,
    PhotoInspectionComponent
  ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  readonly state = inject(SessionStateService);
}
