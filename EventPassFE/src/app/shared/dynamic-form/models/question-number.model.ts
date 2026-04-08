import { QuestionBase } from './question-base.model';

export class NumberQuestion extends QuestionBase<number> {
  override controlType = 'number';
  min?: number;
  max?: number;

  constructor(options: {} = {}) {
    super(options);
    this.min = (options as any)['min'];
    this.max = (options as any)['max'];
  }
}
