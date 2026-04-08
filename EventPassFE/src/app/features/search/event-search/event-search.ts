import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap, catchError } from 'rxjs/operators';
import { of } from 'rxjs';
import { EventSearchService } from '../../../core/services/event-search.service';
import { EventSearchResultDto } from '../../../core/models/event-search-result.dto';

@Component({
  selector: 'app-event-search',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatCardModule,
    MatProgressSpinnerModule,
    MatIconModule,
    MatSnackBarModule
  ],
  templateUrl: './event-search.html',
  styleUrls: ['./event-search.css']
})
export class EventSearchComponent implements OnInit, OnDestroy {
  searchControl = new FormControl('');
  searchResults: EventSearchResultDto[] = [];
  isLoading = false;
  hasSearched = false;
  private searchSubscription?: Subscription;

  constructor(
    private eventSearchService: EventSearchService,
    private router: Router,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.searchSubscription = this.searchControl.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap((query: string | null) => {
          if (!query || query.trim().length === 0) {
            this.hasSearched = false;
            return of([]);
          }
          this.isLoading = true;
          this.hasSearched = true;
          return this.eventSearchService.searchEvents(query.trim()).pipe(
            catchError(() => {
              this.snackBar.open('Error searching events. Please try again.', 'Close', {
                duration: 3000,
                horizontalPosition: 'center',
                verticalPosition: 'top'
              });
              return of([]);
            })
          );
        })
      )
      .subscribe((results) => {
        this.searchResults = results;
        this.isLoading = false;
      });
  }

  ngOnDestroy(): void {
    this.searchSubscription?.unsubscribe();
  }

  onSearch(): void {
    const query = this.searchControl.value;
    if (!query || query.trim().length === 0) {
      this.snackBar.open('Please enter a search term', 'Close', {
        duration: 2000,
        horizontalPosition: 'center',
        verticalPosition: 'top'
      });
      return;
    }
    // Manual search trigger is handled by valueChanges
  }

  viewEventDetails(eventId: number): void {
    this.router.navigate(['/events', eventId]);
  }

  highlightSearchTerm(text: string): string {
    const query = this.searchControl.value;
    if (!query || !text) {
      return text;
    }
    
    const regex = new RegExp(`(${query.trim()})`, 'gi');
    return text.replace(regex, '<strong class="highlight">$1</strong>');
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }
}
