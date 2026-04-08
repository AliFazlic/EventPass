import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';

import { ResponseEventDto } from '../../../core/models/event.model';
import { EventService } from '../../../core/services/event-service';
import { PagedResult } from '../../../core/models/paged-result.model';
import { ConfirmDialogComponent } from '../../../shared/confirm-dialog/confirm-dialog';

@Component({
  selector: 'app-event-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    ReactiveFormsModule,
    MatTableModule,
    MatPaginatorModule,
    MatSnackBarModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatFormFieldModule,
    MatInputModule,
    MatCardModule,
    MatChipsModule,
    MatTooltipModule,
    MatDialogModule
  ],
  templateUrl: './event-list.html',
  styleUrls: ['./event-list.css']
})
export class EventListComponent implements OnInit {
  displayedColumns: string[] = ['name', 'startDate', 'endDate', 'category', 'organizer', 'actions'];
  dataSource = new MatTableDataSource<ResponseEventDto>([]);
  loading = true;
  filterControl = new FormControl('');
  
  // Pagination properties
  totalCount = 0;
  pageNumber = 1;
  pageSize = 10;
  pageSizeOptions = [5, 10, 25, 50];

  constructor(
    private eventService: EventService,
    private snackBar: MatSnackBar,
    private router: Router,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    this.loadEvents();
    this.setupFilter();
  }

  setupFilter(): void {
    this.filterControl.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged()
      )
      .subscribe(value => {
        if (value && value.trim()) {
          this.searchEvents(value.trim());
        } else {
          this.loadEvents();
        }
      });
  }

  searchEvents(name: string): void {
    this.loading = true;
    this.eventService.searchEventsByName(name).subscribe({
      next: (events) => {
        this.dataSource.data = events;
        this.totalCount = events.length;
        this.loading = false;
      },
      error: () => {
        this.snackBar.open('Error searching events', 'Close', { duration: 3000 });
        this.loading = false;
      }
    });
  }

  loadEvents(): void {
    this.loading = true;
    this.eventService.getAllEvents(this.pageNumber, this.pageSize).subscribe({
      next: (result: PagedResult<ResponseEventDto>) => {
        this.dataSource.data = result.items;
        this.totalCount = result.totalCount;
        this.loading = false;
      },
      error: () => {
        this.snackBar.open('Error loading events', 'Close', { duration: 3000 });
        this.loading = false;
      }
    });
  }

  onPageChange(event: PageEvent): void {
    this.pageNumber = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadEvents();
  }

  createEvent(): void {
    this.router.navigate(['/admin/events/create']);
  }

  editEvent(id: number): void {
    this.router.navigate(['/admin/events/edit', id]);
  }

  deleteEvent(id: number): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '420px',
      data: {
        title: 'Delete Event',
        message: 'Are you sure you want to delete this event?',
        confirmText: 'Delete',
        cancelText: 'Cancel'
      }
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (!confirmed) {
        return;
      }

      this.eventService.deleteEvent(id).subscribe({
        next: () => {
          this.snackBar.open('Event deleted successfully', 'Close', { duration: 3000 });
          this.loadEvents();
        },
        error: () => {
          this.snackBar.open('Error deleting event', 'Close', { duration: 3000 });
        }
      });
    });
  }
}
