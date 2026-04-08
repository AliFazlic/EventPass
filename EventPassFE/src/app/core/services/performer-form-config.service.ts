import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { FormFieldConfig } from '../models/form-field-config.model';

@Injectable({
  providedIn: 'root'
})
export class PerformerFormConfigService {

  getFieldConfigs(): Observable<FormFieldConfig[]> {
    const fields: FormFieldConfig[] = [
      {
        key: 'name',
        label: 'Performer Name',
        type: 'text',
        placeholder: 'Enter performer name',
        icon: 'person',
        required: true,
        minLength: 2,
        order: 1
      },
      {
        key: 'imageURL',
        label: 'Image URL',
        type: 'url',
        placeholder: 'https://example.com/image.jpg',
        icon: 'image',
        required: true,
        order: 2
      },
      {
        key: 'website',
        label: 'Website',
        type: 'url',
        placeholder: 'https://performer-website.com',
        icon: 'language',
        required: false,
        order: 3
      },
      {
        key: 'socialMedia',
        label: 'Social Media Links',
        type: 'socialMediaArray',
        order: 4
      }
    ];

    return of(fields);
  }
}
