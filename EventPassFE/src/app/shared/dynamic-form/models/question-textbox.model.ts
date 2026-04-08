import { QuestionBase } from './question-base.model';

export class TextboxQuestion extends QuestionBase<string> {
  override controlType = 'textbox';

  constructor(options: {} = {}) {
    super(options);
    this.type = (options as any)['type'] || 'text';
  }
}
