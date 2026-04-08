import { Injectable } from '@angular/core';
import { Validators } from '@angular/forms';
import { QuestionBase } from '../models/question-base.model';
import { TextboxQuestion } from '../models/question-textbox.model';
import { TextareaQuestion } from '../models/question-textarea.model';
import { DropdownQuestion } from '../models/question-dropdown.model';
import { DateQuestion } from '../models/question-date.model';
import { NumberQuestion } from '../models/question-number.model';
import { PerformerService } from '../../../core/services/performer-service';
import { CategoryService } from '../../../core/services/category-service';
import { OrganizerService } from '../../../core/services/organizer-service';
import { VenueService } from '../../../core/services/venue-service';
import { Observable, forkJoin, map } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class EventQuestionService {
  constructor(
    private performerService: PerformerService,
    private categoryService: CategoryService,
    private organizerService: OrganizerService,
    private venueService: VenueService
  ) {}

  getQuestions(): Observable<QuestionBase<any>[]> {
    return forkJoin({
      performers: this.performerService.getAll(1, 100),
      categories: this.categoryService.getAll(),
      organizers: this.organizerService.getAll(),
      venues: this.venueService.getAllVenues()
    }).pipe(
      map(({ performers, categories, organizers, venues }) => {
        const performerOptions = (performers.items || []).map(p => ({
          key: p.id.toString(),
          value: p.name
        }));

        const categoryOptions = (categories || []).map(c => ({
          key: c.id.toString(),
          value: c.name
        }));

        const organizerOptions = (organizers || []).map(o => ({
          key: o.id.toString(),
          value: `${o.name} (${o.city})`
        }));

        const venueOptions = (venues || []).map(v => ({
          key: v.id.toString(),
          value: v.name
        }));

        const questions: QuestionBase<any>[] = [
          new TextboxQuestion({
            key: 'name',
            label: 'Event Name',
            placeholder: 'Enter event name',
            required: true,
            order: 1,
            validators: [Validators.maxLength(200)]
          }),

          new TextareaQuestion({
            key: 'description',
            label: 'Description',
            placeholder: 'Enter event description',
            required: true,
            order: 2,
            rows: 5,
            validators: [Validators.maxLength(1000)]
          }),

          new TextboxQuestion({
            key: 'bannerURL',
            label: 'Banner URL',
            placeholder: 'https://example.com/banner.jpg',
            required: true,
            order: 3,
            type: 'url',
            validators: [Validators.pattern('https?://.+')]
          }),

          new DateQuestion({
            key: 'startDate',
            label: 'Start Date',
            required: true,
            order: 4
          }),

          new DateQuestion({
            key: 'endDate',
            label: 'End Date',
            required: true,
            order: 5
          }),

          new TextboxQuestion({
            key: 'duration',
            label: 'Duration (HH:MM)',
            placeholder: 'e.g. 02:30',
            required: true,
            order: 6,
            validators: [Validators.pattern(/^\d{1,2}:\d{2}(:\d{2})?$/)]
          }),

          new NumberQuestion({
            key: 'minimumAge',
            label: 'Minimum Age',
            placeholder: 'Enter minimum age',
            required: true,
            order: 7,
            min: 0,
            max: 120,
            validators: [Validators.min(0), Validators.max(120)]
          }),

          new DropdownQuestion({
            key: 'performerID',
            label: 'Performer',
            required: true,
            order: 8,
            options: performerOptions
          }),

          new DropdownQuestion({
            key: 'categoryId',
            label: 'Category',
            required: true,
            order: 9,
            options: categoryOptions
          }),

          new DropdownQuestion({
            key: 'organizerID',
            label: 'Organizer',
            required: true,
            order: 10,
            options: organizerOptions
          }),

          new DropdownQuestion({
            key: 'venueId',
            label: 'Venue',
            required: true,
            order: 11,
            options: venueOptions
          })
        ];

        return questions.sort((a, b) => a.order - b.order);
      })
    );
  }
}
