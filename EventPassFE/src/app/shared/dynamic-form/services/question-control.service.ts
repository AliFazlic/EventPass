import { Injectable } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { QuestionBase } from '../models/question-base.model';

@Injectable({
  providedIn: 'root'
})
export class QuestionControlService {
  constructor() {}

  toFormGroup(questions: QuestionBase<any>[]): FormGroup {
    const group: any = {};

    questions.forEach(question => {
      const validators = [...question.validators];
      
      if (question.required) {
        validators.push(Validators.required);
      }

      group[question.key] = new FormControl(
        question.value || null,
        validators
      );
    });

    return new FormGroup(group);
  }
}
