import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { computed, signal } from '@angular/core';
import { AppComponent } from './app.component';
import { SessionStateService } from './core/session-state.service';

describe('AppComponent', () => {
  beforeEach(async () => {
    const session = signal(null);
    const slots = signal([]);
    const photoResult = signal(null);
    const busy = signal(false);
    const error = signal<string | null>(null);
    const hubState = signal('idle');
    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        {
          provide: SessionStateService,
          useValue: {
            session,
            slots,
            photoResult,
            busy,
            error,
            hubState,
            latestHypothesis: computed(() => null),
            startSession: () => {},
            bookSlot: () => {},
            analyzePhoto: () => {},
            endSession: () => {}
          }
        }
      ]
    }).compileComponents();
  });

  it('should create the voice diagnostic shell', () => {
    const fixture = TestBed.createComponent(AppComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
