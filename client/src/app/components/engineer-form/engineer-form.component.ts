import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { CreateEngineerDto } from '../../models/engineer.model';
import { EngineerService } from '../../services/engineer.service';

@Component({
  selector: 'app-engineer-form',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './engineer-form.component.html',
  styles: [],
})
export class EngineerFormComponent {
  private fb = inject(FormBuilder);
  private engineerService = inject(EngineerService);
  private router = inject(Router);

  isSubmitting = signal(false);
  errorMessage = signal<string | null>(null);
  videoUrl = signal<string | null>(null);

  engineerForm = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    fullName: ['', Validators.required],
    countryCode: ['+1', Validators.required],
    mobileNumber: ['', [Validators.required, Validators.pattern(/^[0-9]+$/)]],
    city: [''],
    country: ['', Validators.required],
    workPreference: ['', Validators.required],
    personalIntroVideoUrl: [''],
  });

  get emailControl() {
    return this.engineerForm.get('email');
  }

  get fullNameControl() {
    return this.engineerForm.get('fullName');
  }

  get mobileNumberControl() {
    return this.engineerForm.get('mobileNumber');
  }

  get countryControl() {
    return this.engineerForm.get('country');
  }

  get workPreferenceControl() {
    return this.engineerForm.get('workPreference');
  }

  introduceYourself(): void {
    const mockVideoUrl = 'https://example.com/video/' + Date.now();
    this.videoUrl.set(mockVideoUrl);
    this.engineerForm.patchValue({ personalIntroVideoUrl: mockVideoUrl });
  }

  onSubmit(): void {
    if (this.engineerForm.invalid) {
      this.engineerForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const createDto: CreateEngineerDto = this.engineerForm.getRawValue();

    this.engineerService.createEngineer(createDto).subscribe({
      next: () => {
        this.router.navigate(['/success']);
      },
      error: (error) => {
        this.errorMessage.set(error.error || 'Failed to submit engineer profile');
        this.isSubmitting.set(false);
      },
      complete: () => {
        this.isSubmitting.set(false);
      },
    });
  }
}
