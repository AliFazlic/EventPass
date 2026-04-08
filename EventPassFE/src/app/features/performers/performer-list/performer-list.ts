import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { PerformerService } from '../../../core/services/performer-service';
import { Performer } from '../../../core/models/performer.model';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { PagedResult } from '../../../core/models/paged-result.model';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { ConfirmDialogComponent } from '../../../shared/confirm-dialog/confirm-dialog';

@Component({
  selector: 'app-performer-list',
  standalone: true,
  templateUrl: './performer-list.html',
  styleUrls: ['./performer-list.css'],
  imports: [
    CommonModule,
    RouterModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatIconModule,
    MatButtonModule,
    MatCardModule,
    MatSnackBarModule,
    MatProgressSpinnerModule,
    MatFormFieldModule,
    MatInputModule,
    ReactiveFormsModule,
    MatChipsModule,
    MatTooltipModule,
    MatDialogModule
  ]
})
export class PerformerListComponent implements OnInit {
  displayedColumns: string[] = ['name', 'website', 'socialCount', 'actions'];
  dataSource = new MatTableDataSource<Performer>([]);
  loading = false;

  filterControl = new FormControl('');

  // Pagination properties
  totalCount = 0;
  pageNumber = 1;
  pageSize = 10;
  pageSizeOptions = [5, 10, 25, 50];

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  constructor(
    private performerService: PerformerService,
    private snackBar: MatSnackBar,
    private router: Router,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    this.loadPerformers();

    this.filterControl.valueChanges
      .pipe(debounceTime(300), distinctUntilChanged())
      .subscribe(value => {
        if (value && value.trim()) {
          // Client-side filter for now (you can implement backend search if needed)
          this.dataSource.filter = value.trim().toLowerCase();
        } else {
          this.dataSource.filter = '';
        }
      });
  }

  loadPerformers(): void {
    this.loading = true;
    this.performerService.getAll(this.pageNumber, this.pageSize).subscribe({
      next: (result: PagedResult<Performer>) => {
        this.dataSource.data = result.items;
        this.totalCount = result.totalCount;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Error loading performers.', 'OK', {
          duration: 3000
        });
      }
    });
  }

  onPageChange(event: PageEvent): void {
    this.pageNumber = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadPerformers();
  }

  applyFilter(value: string): void {
    this.dataSource.filter = value.trim().toLowerCase();
  }

  create(): void {
    this.router.navigate(['/admin/performers/create']);
  }

  edit(row: Performer): void {
    this.router.navigate(['/admin/performers/edit', row.id]);
  }

  delete(row: Performer): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '420px',
      data: {
        title: 'Delete Performer',
        message: `Are you sure you want to delete performer \"${row.name}\"?`,
        confirmText: 'Delete',
        cancelText: 'Cancel'
      }
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (!confirmed) return;

      this.loading = true;

      this.performerService.delete(row.id).subscribe({
        next: () => {
          this.snackBar.open('Performer deleted successfully.', 'OK', {
            duration: 2500
          });
          this.loadPerformers();
        },
        error: () => {
          this.loading = false;
          this.snackBar.open('Error deleting performer.', 'OK', {
            duration: 3000
          });
        }
      });
    });
  }

  getSocialCount(row: Performer): number {
    return row.socialMedia?.length ?? 0;
  }
}
