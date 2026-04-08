import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { createUpdateVenueDto } from '../dtos/venue/create-update-venue.dto.';
import { venueTypeDto } from '../dtos/venue/venue-type.dto';
import { VenueResponseDto } from '../dtos/venue/venue-response.dto';
import { createSectionDto } from '../dtos/venue/create-section.dto';
import { responseSectionDto } from '../dtos/venue/response-section.dto';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class VenueService {
  private http = inject(HttpClient);
  private baseApiUrl = `${environment.apiUrl}/api`;

  addVenue(newVenue: createUpdateVenueDto) {
    return this.http.post(`${this.baseApiUrl}/Venue`, newVenue);
  }

  getVenueTypes() {
    return this.http.get<venueTypeDto[]>(`${this.baseApiUrl}/VenueTypes`);
  }

  getVenueById(id: number) {
    return this.http.get<VenueResponseDto>(`${this.baseApiUrl}/Venue/${id}`);
  }

  updateVenue(venue: createUpdateVenueDto, id: number) {
    return this.http.put(`${this.baseApiUrl}/Venue/${id}`, venue);
  }

  getAllVenues() {
    return this.http.get<VenueResponseDto[]>(`${this.baseApiUrl}/Venue`);
  }

  addSectiontoVenue(section: createSectionDto) {
    return this.http.post(`${this.baseApiUrl}/Section`, section);
  }

  getSectionsByVenue(venueId: number) {
    return this.http.get<responseSectionDto[]>(`${this.baseApiUrl}/Section/venue/${venueId}`);
  }

  deleteVenue(venueId: number) {
    return this.http.delete(`${this.baseApiUrl}/Venue/${venueId}`);
  }

  deleteSection(sectionId: number) {
    return this.http.delete(`${this.baseApiUrl}/Section/${sectionId}`);
  }

  updateSection(section: { id: number; name: string; capacity: number }) {
    return this.http.put(`${this.baseApiUrl}/Section/${section.id}`, {
      name: section.name,
      capacity: section.capacity,
    });
  }
}
