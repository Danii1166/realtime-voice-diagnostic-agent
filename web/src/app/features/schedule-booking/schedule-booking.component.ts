import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { SessionStateService } from '../../core/session-state.service';

@Component({
  selector: 'app-schedule-booking',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './schedule-booking.component.html',
  styleUrl: './schedule-booking.component.scss'
})
export class ScheduleBookingComponent {
  readonly state = inject(SessionStateService);

  book(slotId: string): void {
    void this.state.bookSlot(slotId, 'Booked from diagnostic console');
  }
}
