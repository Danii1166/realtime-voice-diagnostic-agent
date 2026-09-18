import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { SessionStateService } from '../../core/session-state.service';

@Component({
  selector: 'app-photo-inspection',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './photo-inspection.component.html',
  styleUrl: './photo-inspection.component.scss'
})
export class PhotoInspectionComponent {
  readonly state = inject(SessionStateService);
  readonly preview = signal<string | null>(null);
  readonly fileName = signal<string | null>(null);

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) {
      return;
    }

    const reader = new FileReader();
    reader.onload = () => {
      const result = String(reader.result ?? '');
      this.preview.set(result);
      this.fileName.set(file.name);
    };
    reader.readAsDataURL(file);
  }

  analyze(): void {
    const image = this.preview();
    if (!image) {
      return;
    }
    void this.state.analyzePhoto(image, this.fileName() ?? undefined);
  }
}
