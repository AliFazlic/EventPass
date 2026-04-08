import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { CreatePerformerDto } from '../../../core/dtos/performers/CreatePerformerDto';
import { UpdatePerformerDto } from '../../../core/dtos/performers/UpdatePerformerDto';
import { Performer } from '../../../core/models/performer.model';
import { PerformerService } from '../../../core/services/performer-service';
import { PerformerQuestionService } from '../../../shared/dynamic-form/services/performer-question.service';
import { QuestionBase } from '../../../shared/dynamic-form/models/question-base.model';
import { DynamicFormComponent } from '../../../shared/dynamic-form/components/dynamic-form/dynamic-form.component';

@Component({
  selector: 'app-performer-form',
  standalone: true,
  templateUrl: './performer-form.html',
  styleUrls: ['./performer-form.css'],
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatIconModule,
    MatSnackBarModule,
    MatProgressSpinnerModule,
    DynamicFormComponent
  ]
})
export class PerformerFormComponent implements OnInit {
  questions: QuestionBase<any>[] = [];
  isEditMode = false;
  performerId?: number;
  isLoading = false;
  submitButtonText = 'Create Performer';

  constructor(
    private performerService: PerformerService,
    private performerQuestionService: PerformerQuestionService,
    private route: ActivatedRoute,
    private router: Router,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.isLoading = true;

    // Check if we're in edit mode
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isEditMode = true;
      this.performerId = +idParam;
      this.submitButtonText = 'Update Performer';
    }

    // If in edit mode, load performer first, then questions with initial values
    if (this.isEditMode && this.performerId) {
      this.loadPerformerAndQuestions(this.performerId);
    } else {
      // Create mode - just load questions
      this.loadQuestions();
    }
  }

  loadQuestions(): void {
    this.performerQuestionService.getQuestions().subscribe({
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

  loadPerformerAndQuestions(id: number): void {
    // First load the performer data
    this.performerService.getById(id).subscribe({
      next: (performer: Performer) => {
        // Then load questions with initial values
        this.performerQuestionService.getQuestions().subscribe({
          next: (questions) => {
            // Set initial values on each question
            questions.forEach(q => {
              switch (q.key) {
                case 'name':
                  q.value = performer.name;
                  break;
                case 'imageURL':
                  q.value = performer.imageURL;
                  break;
                case 'website':
                  q.value = performer.website;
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
        this.isLoading = false;
        this.snackBar.open('Error while loading performer.', 'OK', {
          duration: 3000
        });
        this.router.navigate(['/admin/performers']);
      }
    });
  }

  onSubmit(formData: any): void {
    this.isLoading = true;

    if (this.isEditMode && this.performerId != null) {
      const updateDto: UpdatePerformerDto = {
        name: formData.name,
        imageURL: formData.imageURL,
        website: formData.website,
        socialMedia: [] // Note: Social media management simplified for now
      };

      this.performerService.update(this.performerId, updateDto).subscribe({
        next: () => {
          this.isLoading = false;
          this.snackBar.open('Performer updated successfully.', 'OK', {
            duration: 2500
          });
          this.router.navigate(['/admin/performers']);
        },
        error: () => {
          this.isLoading = false;
          this.snackBar.open('Error while updating performer.', 'OK', {
            duration: 3000
          });
        }
      });
    } else {
      const createDto: CreatePerformerDto = {
        name: formData.name,
        imageURL: formData.imageURL,
        website: formData.website,
        socialMedia: [] // Note: Social media management simplified for now
      };

      this.performerService.create(createDto).subscribe({
        next: () => {
          this.isLoading = false;
          this.snackBar.open('Performer created successfully.', 'OK', {
            duration: 2500
          });
          this.router.navigate(['/admin/performers']);
        },
        error: () => {
          this.isLoading = false;
          this.snackBar.open('Error while creating performer.', 'OK', {
            duration: 3000
          });
        }
      });
    }
  }

  onCancel(): void {
    this.router.navigate(['/admin/performers']);
  }
}
