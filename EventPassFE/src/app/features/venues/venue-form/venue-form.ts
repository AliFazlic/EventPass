import { Component, inject, OnInit } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';
import {
  FormControl,
  FormGroup,
  Validators,
  ReactiveFormsModule,
} from '@angular/forms';
import { CommonModule } from '@angular/common';
import { MatSelect, MatOption } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { venueTypeDto } from '../../../core/dtos/venue/venue-type.dto';
import { VenueService } from '../../../core/services/venue-service';
import { createUpdateVenueDto } from '../../../core/dtos/venue/create-update-venue.dto.';
import { VenueResponseDto } from '../../../core/dtos/venue/venue-response.dto';
import { ActivatedRoute, Router } from '@angular/router';
import { SectionForm } from '../section-form/section-form';
import { createSectionDto } from '../../../core/dtos/venue/create-section.dto';
import { responseSectionDto } from '../../../core/dtos/venue/response-section.dto';
import { SectionTable } from '../section-table/section-table';

@Component({
  selector: 'app-venue-form',
  imports: [
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatDividerModule,
    ReactiveFormsModule,
    CommonModule,
    MatSelect,
    MatOption,
    MatSnackBarModule,
    SectionForm,
    SectionTable,
  ],
  templateUrl: './venue-form.html',
  styleUrl: './venue-form.css',
})
export class VenueForm implements OnInit {
  venueForm = new FormGroup({
    name: new FormControl('', { validators: Validators.required }),
    address: new FormControl('', { validators: Validators.required }),
    city: new FormControl('', { validators: Validators.required }),
    country: new FormControl('', { validators: Validators.required }),
    postalCode: new FormControl(1, {
      validators: [Validators.required, Validators.min(1)],
    }),
    capacity: new FormControl(1, {
      validators: [Validators.required, Validators.min(1)],
    }),
    venueTypeID: new FormControl(1, {
      validators: [Validators.min(1), Validators.required],
    }),
  });

  private venueService = inject(VenueService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private snackBar = inject(MatSnackBar);

  venueTypes: venueTypeDto[] = [];
  editMode = false;
  venueId: number | null = null;
  showSectionForm = false;
  showSectionTable = false;
  isSubmitting = false;

  ngOnInit(): void {
    this.loadVenueTypes();
  }

  loadVenueTypes() {
    this.venueService.getVenueTypes().subscribe({
      next: (data) => {
        this.venueTypes = data;
        this.initializeVenueForm();
      },
      error: () => {
        this.initializeVenueForm();
      },
    });
  }

  initializeVenueForm() {
    this.route.params.subscribe((params) => {
      const id = params['id'];

      if (id) {
        this.venueId = Number(id);
        this.editMode = true;
        this.loadVenue(this.venueId);
      } else {
        this.editMode = false;
        this.venueId = null;
        this.venueForm.reset();
      }
    });
  }

  existingSections: responseSectionDto[] = [];
  displayedSections: responseSectionDto[] = [];

  loadVenue(id: number) {
    this.venueService.getVenueById(id).subscribe({
      next: (data: VenueResponseDto) => {
        const venueTypeID = this.mapVenueTypeToID(data.venueType);

        this.venueService.getSectionsByVenue(id).subscribe({
          next: (sectionsData) => {
            this.existingSections = sectionsData;
            this.displayedSections = [...sectionsData];
          },
        });

        this.venueForm.patchValue({
          name: data.name,
          address: data.adress,
          city: data.city,
          country: data.country,
          postalCode: data.postalCode,
          capacity: data.capacity,
          venueTypeID,
        });
      },
      error: (err) => {
        if (err.status === 404) {
          this.snackBar.open(`Venue with ID ${id} not found.`, 'Close', { duration: 3000 });
          this.router.navigate(['/admin/venues/create']);
        }
      },
    });
  }

  private mapVenueTypeToID(venueTypeName: string): number {
    const venueType = this.venueTypes.find((t) => t.name === venueTypeName);
    return venueType ? venueType.id : 1;
  }

  private newSections: { name: string; capacity: number }[] = [];

  addSection(newSection: { name: string; capacity: number }) {
    this.newSections.push(newSection);
    this.displayedSections.push({
      name: newSection.name,
      capacity: newSection.capacity,
      id: -1,
    });
  }

  isFormValid(): boolean {
    return this.venueForm.valid;
  }

  finishVenue() {
    if (!this.isFormValid() || this.isSubmitting) {
      this.venueForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;

    const venueData: createUpdateVenueDto = {
      name: this.venueForm.controls.name.value || '',
      adress: this.venueForm.controls.address.value || '',
      city: this.venueForm.controls.city.value || '',
      country: this.venueForm.controls.country.value || '',
      postalCode: this.venueForm.controls.postalCode.value || 1,
      capacity: this.venueForm.controls.capacity.value || 1,
      venueTypeID: this.venueForm.controls.venueTypeID.value || 1,
    };

    if (this.editMode && this.venueId) {
      this.venueService.updateVenue(venueData, this.venueId).subscribe({
        next: () => {
          if (this.newSections.length > 0) {
            for (const section of this.newSections) {
              const sectionDto: createSectionDto = {
                name: section.name,
                capacity: section.capacity,
                venueId: Number(this.venueId),
              };
              this.venueService.addSectiontoVenue(sectionDto).subscribe();
            }
          }

          this.isSubmitting = false;
          this.snackBar.open('Venue updated successfully.', 'Close', { duration: 3000 });
        },
        error: () => {
          this.isSubmitting = false;
          this.snackBar.open('Error updating venue.', 'Close', { duration: 3000 });
        },
      });
    } else {
      this.venueService.addVenue(venueData).subscribe({
        next: (response) => {
          for (const section of this.newSections) {
            const sectionDto: createSectionDto = {
              name: section.name,
              capacity: section.capacity,
              venueId: Number(response),
            };
            this.venueService.addSectiontoVenue(sectionDto).subscribe();
          }

          this.isSubmitting = false;
          this.snackBar.open('Venue created successfully.', 'Close', { duration: 3000 });
          this.router.navigate(['/admin/venues']);
        },
        error: () => {
          this.isSubmitting = false;
          this.snackBar.open('Error adding venue.', 'Close', { duration: 3000 });
        },
      });
    }
  }

  toggleSectionForm(): void {
    if (this.showSectionTable) {
      this.showSectionTable = false;
    }
    this.showSectionForm = !this.showSectionForm;
  }

  toggleSectionTable(): void {
    if (this.showSectionForm) {
      this.showSectionForm = false;
    }
    this.showSectionTable = !this.showSectionTable;
  }

  deleteSection(toDelete: responseSectionDto): void {
    if (toDelete.id < 0) {
      const indexDisplay = this.displayedSections.findIndex(
        (i) => i.capacity === toDelete.capacity && i.name === toDelete.name
      );
      this.displayedSections.splice(indexDisplay, 1);
      const indexAdd = this.newSections.findIndex(
        (i) => i.capacity === toDelete.capacity && i.name === toDelete.name
      );
      this.newSections.splice(indexAdd, 1);
    }

    if (toDelete.id > 0) {
      const indexDisplay = this.displayedSections.findIndex((i) => i.id === toDelete.id);
      this.displayedSections.splice(indexDisplay, 1);
      this.venueService.deleteSection(toDelete.id).subscribe();
    }
  }

  updateSection(updatedSection: {
    id: number;
    oldName: string;
    newName: string;
    oldCapacity: number;
    newCapacity: number;
  }): void {
    if (updatedSection.id < 0) {
      const index = this.newSections.findIndex(
        (s) => s.name === updatedSection.oldName && s.capacity === updatedSection.oldCapacity
      );
      if (index >= 0) {
        this.newSections[index] = {
          name: updatedSection.newName,
          capacity: updatedSection.newCapacity,
        };
      }
    } else {
      const index = this.displayedSections.findIndex((s) => s.id === updatedSection.id);
      if (index >= 0) {
        this.displayedSections[index] = {
          ...this.displayedSections[index],
          name: updatedSection.newName,
          capacity: updatedSection.newCapacity,
        };
      }

      this.venueService
        .updateSection({
          id: updatedSection.id,
          name: updatedSection.newName,
          capacity: updatedSection.newCapacity,
        })
        .subscribe();
    }
  }
}
