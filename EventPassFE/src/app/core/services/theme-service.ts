import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

export type ThemeMode = 'light' | 'dark';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly storageKey = 'eventpass-theme';
  private readonly themeModeSubject = new BehaviorSubject<ThemeMode>('light');

  readonly themeMode$ = this.themeModeSubject.asObservable();

  initializeTheme(): void {
    const savedTheme = localStorage.getItem(this.storageKey) as ThemeMode | null;

    if (savedTheme === 'light' || savedTheme === 'dark') {
      this.setTheme(savedTheme);
      return;
    }

    this.setTheme('light');
  }

  toggleTheme(): void {
    const current = this.themeModeSubject.value;
    this.setTheme(current === 'dark' ? 'light' : 'dark');
  }

  setTheme(mode: ThemeMode): void {
    const root = document.documentElement;
    root.classList.toggle('dark-theme', mode === 'dark');

    localStorage.setItem(this.storageKey, mode);
    this.themeModeSubject.next(mode);
  }
}
