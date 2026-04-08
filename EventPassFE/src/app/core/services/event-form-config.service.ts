import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { FormFieldConfig } from '../models/form-field-config.model';

@Injectable({
  providedIn: 'root'
})
export class EventFormConfigService {

  getFieldConfigs(): Observable<FormFieldConfig[]> {
    const fields: FormFieldConfig[] = [
      {
        key: 'name',
        label: 'Event Name',
        type: 'text',
        placeholder: 'Enter event name',
        icon: 'title',
        required: true,
        maxLength: 100,
        order: 1
      },
      {
        key: 'description',
        label: 'Description',
        type: 'textarea',
        placeholder: 'Enter event description',
        icon: 'description',
        required: true,
        maxLength: 500,
        order: 2
      },
      {
        key: 'bannerURL',
        label: 'Banner URL',
        type: 'url',
        placeholder: 'https://example.com/banner.jpg',
        icon: 'image',
        required: false,
        order: 3
      },
      {
        key: 'startDate',
        label: 'Start Date & Time',
        type: 'date',
        icon: 'event',
        required: true,
        order: 4
      },
      {
        key: 'endDate',
        label: 'End Date & Time',
        type: 'date',
        icon: 'event_available',
        required: true,
        order: 5
      },
      {
        key: 'duration',
        label: 'Duration',
        type: 'text',
        icon: 'timer',
        required: true,
        order: 6
      },
      {
        key: 'minimumAge',
        label: 'Minimum Age',
        type: 'number',
        icon: 'supervisor_account',
        required: false,
        min: 0,
        max: 100,
        order: 7
      },
      {
        key: 'performerID',
        label: 'Performer',
        type: 'dropdown',
        icon: 'person',
        required: true,
        options: [],
        order: 8
      },
      {
        key: 'categoryId',
        label: 'Category',
        type: 'dropdown',
        icon: 'category',
        required: true,
        options: [],
        order: 9
      },
      {
        key: 'organizerID',
        label: 'Organizer',
        type: 'dropdown',
        icon: 'business',
        required: true,
        options: [],
        order: 10
      },
      {
        key: 'venueId',
        label: 'Venue',
        type: 'dropdown',
        icon: 'location_on',
        required: true,
        options: [],
        order: 11
      }
    ];

    return of(fields);
  }
}
