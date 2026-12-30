import { HttpClient } from '@angular/common/http';
import { Component, afterNextRender, inject, signal } from '@angular/core';

interface Trip { id: string; title: string; startDate: string; }

@Component({
  selector: 'app-root',
  template: `
    <button (click)="add()">Add test trip</button>
    @for (trip of trips(); track trip.id) {
      <p>{{ trip.title }} ({{ trip.startDate }})</p>
    }
  `,
})
export class App {
  private http = inject(HttpClient);
  trips = signal<Trip[]>([]);

  constructor() {
    afterNextRender(() => this.load());
  }

  load() {
    this.http.get<Trip[]>('/api/trips').subscribe(t => this.trips.set(t));
  }

  add() {
    const trip = { title: 'Hampi weekend', startDate: '2027-01-09' };
    this.http.post('/api/trips', trip).subscribe(() => this.load());
  }
}