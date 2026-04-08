import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';

import { EventService } from '../../../../app/core/services/event-service';
import { CreateEventDto, UpdateEventDto } from '../../../../app/core/models/event.model';
import { EventQuestionService } from '../../../shared/dynamic-form/services/event-question.service';
import { QuestionBase } from '../../../shared/dynamic-form/models/question-base.model';
import { DynamicFormComponent } from '../../../shared/dynamic-form/components/dynamic-form/dynamic-form.component';

@Component({
  selector: 'app-event-form',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatProgressSpinnerModule,
    MatCardModule,
    MatSnackBarModule,
    MatIconModule,
    DynamicFormComponent
  ],
  templateUrl: './event-form.html',
  styleUrls: ['./event-form.css']
})
export class EventFormComponent implements OnInit {
  questions: QuestionBase<any>[] = [];
  isEditMode = false;
  eventId: number | null = null;
  isLoading = false;
  submitButtonText = 'Create Event';

  constructor(
    private eventService: EventService,
    private eventQuestionService: EventQuestionService,
    private snackBar: MatSnackBar,
    private router: Router,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.isLoading = true;

    // Check if we're in edit mode
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.eventId = +id;
      this.submitButtonText = 'Update Event';
    }

    // If in edit mode, load event first, then questions with initial values
    if (this.isEditMode && this.eventId) {
      this.loadEventAndQuestions(this.eventId);
    } else {
      // Create mode - just load questions
      this.loadQuestions();
    }
  }

  loadQuestions(): void {
    this.eventQuestionService.getQuestions().subscribe({
      next: (questions) => {
        this.questions = questions;
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
        this.snackBar.open('Error loading form configuration.', 'OK', { duration: 3000 });
      }
    });
  }

  loadEventAndQuestions(id: number): void {
    // First load the event data
    this.eventService.getEventById(id).subscribe({
      next: (event) => {
        // Then load questions with initial values
        this.eventQuestionService.getQuestions().subscribe({
          next: (questions) => {
            // Set initial values on each question
            questions.forEach(q => {
              switch (q.key) {
                case 'name':
                  q.value = event.name;
                  break;
                case 'description':
                  q.value = event.description;
                  break;
                case 'bannerURL':
                  q.value = event.bannerURL;
                  break;
                case 'startDate':
                  q.value = new Date(event.startDate);
                  break;
                case 'endDate':
                  q.value = new Date(event.endDate);
                  break;
                case 'duration':
                  q.value = event.duration;
                  break;
                case 'minimumAge':
                  q.value = event.minimumAge;
                  break;
                case 'performerID':
                  q.value = event.performerID?.toString() || null;
                  break;
                case 'categoryId':
                  q.value = event.categoryId?.toString() || null;
                  break;
                case 'organizerID':
                  q.value = event.organizerID?.toString() || null;
                  break;
                case 'venueId':
                  const venueId = (event as any).venueId ?? (event as any).venue?.id;
                  q.value = venueId?.toString() || null;
                  break;
              }
            });
            
            this.questions = questions;
            this.isLoading = false;
          },
          error: () => {
            this.isLoading = false;
            this.snackBar.open('Error loading form configuration.', 'OK', { duration: 3000 });
          }
        });
      },
      error: () => {
        this.snackBar.open('Error loading event', 'Close', { duration: 3000 });
        this.isLoading = false;
      }
    });
  }

  onSubmit(formData: any): void {
    this.isLoading = true;
    const eventData = this.prepareFormData(formData);

    if (this.isEditMode && this.eventId) {
      this.updateEvent(eventData);
    } else {
      this.createEvent(eventData);
    }
  }

  private prepareFormData(formValue: any): CreateEventDto {
    let durationWithSec = formValue.duration;
    if (/^\d{1,2}:\d{2}$/.test(durationWithSec)) {
      durationWithSec += ':00';
    }

    const eventData: CreateEventDto = {
      name: formValue.name,
      description: formValue.description,
      bannerURL: formValue.bannerURL,
      startDate: new Date(formValue.startDate).toISOString(),
      endDate: new Date(formValue.endDate).toISOString(),
      duration: durationWithSec,
      minimumAge: Number(formValue.minimumAge),
      performerID: Number(formValue.performerID),
      categoryId: Number(formValue.categoryId),
      organizerID: Number(formValue.organizerID),
      venueId: Number(formValue.venueId)
    };

    return eventData;
  }

  private createEvent(eventData: CreateEventDto): void {
    this.eventService.createEvent(eventData).subscribe({
      next: () => {
        this.isLoading = false;
        this.snackBar.open('Event created successfully!', 'Close', { duration: 3000 });
        this.router.navigate(['/admin/events']);
      },
      error: (err) => {
        this.isLoading = false;
        this.snackBar.open(`Error creating event: ${this.extractErrorMessage(err)}`, 'Close', { duration: 5000 });
      }
    });
  }

  private updateEvent(eventData: UpdateEventDto): void {
    if (!this.eventId) return;

    this.eventService.updateEvent(this.eventId, eventData).subscribe({
      next: () => {
        this.isLoading = false;
        this.snackBar.open('Event updated successfully!', 'Close', { duration: 3000 });
        this.router.navigate(['/admin/events']);
      },
      error: (err) => {
        this.isLoading = false;
        this.snackBar.open(`Error updating event: ${this.extractErrorMessage(err)}`, 'Close', { duration: 5000 });
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/events']);
  }

  private extractErrorMessage(err: any): string {
    const validationErrors = err?.error?.Errors;
    if (Array.isArray(validationErrors) && validationErrors.length > 0) {
      const firstValidationMessage = validationErrors[0]?.ErrorMessage;
      if (firstValidationMessage) {
        return firstValidationMessage;
      }
    }

    return err?.error?.message || err?.error?.Message || err?.message || 'Unknown error';
  }
}
