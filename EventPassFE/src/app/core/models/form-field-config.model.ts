export interface FormFieldConfig {
  key: string;
  label: string;
  type: 'text' | 'textarea' | 'url' | 'number' | 'date' | 'dropdown' | 'socialMediaArray';
  placeholder?: string;
  icon?: string;
  required?: boolean;
  minLength?: number;
  maxLength?: number;
  min?: number;
  max?: number;
  options?: { value: any; label: string }[];
  order?: number;
}
