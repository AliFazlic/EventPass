import { QuestionBase } from './question-base.model';

export class TextareaQuestion extends QuestionBase<string> {
  override controlType = 'textarea';
  rows: number;

  constructor(options: {} = {}) {
    super(options);
    this.rows = (options as any)['rows'] || 4;
  }
}
