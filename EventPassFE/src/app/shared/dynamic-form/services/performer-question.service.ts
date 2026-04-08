import { Injectable } from '@angular/core';
import { Validators } from '@angular/forms';
import { QuestionBase } from '../models/question-base.model';
import { TextboxQuestion } from '../models/question-textbox.model';
import { Observable, of } from 'rxjs';

const urlPattern = /^(https?:\/\/)([a-zA-Z0-9-]+\.)+[a-zA-Z]{2,}(\/[^\s]*)?$/;

@Injectable({
  providedIn: 'root'
})
export class PerformerQuestionService {
  constructor() {}

  getQuestions(): Observable<QuestionBase<any>[]> {
    const questions: QuestionBase<any>[] = [
      new TextboxQuestion({
        key: 'name',
        label: 'Performer Name',
        placeholder: 'Enter performer name',
        required: true,
        order: 1,
        validators: [Validators.minLength(2), Validators.maxLength(100)]
      }),

      new TextboxQuestion({
        key: 'imageURL',
        label: 'Image URL',
        placeholder: 'https://example.com/image.jpg',
        required: true,
        order: 2,
        type: 'url',
        validators: [Validators.pattern(urlPattern)]
      }),

      new TextboxQuestion({
        key: 'website',
        label: 'Website',
        placeholder: 'https://example.com',
        required: true,
        order: 3,
        type: 'url',
        validators: [Validators.pattern(urlPattern)]
      })
    ];

    return of(questions.sort((a, b) => a.order - b.order));
  }
}
