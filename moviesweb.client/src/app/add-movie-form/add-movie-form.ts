import { Component, inject, OnInit, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { MovieService } from '../services/movie-service';
import { AuthService } from '../services/auth-service';
import { Router, RouterLink } from '@angular/router';
import { PlanTier } from '../../DTOs/movie.model';
import { SubscriptionService } from '../services/subscription-service';

@Component({
  imports: [FormsModule, ReactiveFormsModule, RouterLink],
  selector: 'app-add-movie-form',
  styleUrl: './add-movie-form.css',
  templateUrl: './add-movie-form.html',
})
export class AddMovieForm implements OnInit {
  private fb = inject(FormBuilder);
  private movieService = inject(MovieService);
  private authService = inject(AuthService);
  private subscriptionService = inject(SubscriptionService);
  private router = inject(Router);

  isSubmitting = false;
  errorMessage: string | null = null;
  isCheckingSubscription = signal(true);
  subscriptionTier = signal<PlanTier | null>(null);
  readonly PlanTier = PlanTier;

  get canManageMovies(): boolean {
    const roles = this.authService.currentUser()?.roles ?? [];
    return roles.includes('Admin') || roles.includes('Manager');
  }

  get canSubmitMovie(): boolean {
    return this.canManageMovies || this.subscriptionTier() === PlanTier.Premium;
  }

  ngOnInit(): void {
    if (this.canManageMovies) {
      this.isCheckingSubscription.set(false);
      return;
    }

    this.subscriptionService.getMySubscription().subscribe({
      next: (subscription) => {
        this.subscriptionTier.set(subscription.tierLevel);
        this.isCheckingSubscription.set(false);
      },
      error: (error: unknown) => {
        console.error('Could not verify subscription plan:', error);
        this.isCheckingSubscription.set(false);
        this.errorMessage = 'Could not verify your subscription plan. Please try again.';
      }
    });
  }

  movieForm: FormGroup = this.fb.group({
    title: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    description: ['', [Validators.required, Validators.minLength(5), Validators.maxLength(400)]],
    genre: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(30)]],
    releaseYear: [new Date().getFullYear(), [Validators.required, Validators.min(1890), Validators.max(new Date().getFullYear() + 1)]],
    rating: [8.0, [Validators.required, Validators.min(0.1), Validators.max(10)]],
    duration: ['', [Validators.required, Validators.pattern(/^(?:[01]?\d|20)h\s*(?:[0-5]?\d|60)m$/)]],
    posterUrl: [null],
    movieUrl: [null],
    requiredPlanTier: [PlanTier.Free]
  });

  onSubmit(): void {
    if (!this.canSubmitMovie) {
      this.errorMessage = 'A Premium subscription is required to suggest movies.';
      return;
    }

    if (this.movieForm.invalid) {
      this.movieForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = null;

    const movie = this.movieForm.getRawValue();
    const request = this.canManageMovies
      ? this.movieService.createPublishedMovie(movie)
      : this.movieService.suggestMovie(movie);

    request.subscribe({
      next: () => {
        this.isSubmitting = false;
        this.router.navigate(['/all']);
      },
      error: (err: HttpErrorResponse) => {
        console.error('Error adding movie:', err);
        this.errorMessage = this.getServerErrorMessage(err);
        this.isSubmitting = false;
      }
    });
  }

  private getServerErrorMessage(error: HttpErrorResponse): string {
    if (
      typeof error.error === 'object' &&
      error.error !== null &&
      typeof error.error.message === 'string'
    ) {
      return error.error.message;
    }

    if (Array.isArray(error.error)) {
      const messages = error.error
        .map((item: unknown) => {
          if (typeof item !== 'object' || item === null) return null;
          const message = (item as Record<string, unknown>)['errorMessage'];
          return typeof message === 'string' ? message : null;
        })
        .filter((message): message is string => message !== null);

      if (messages.length > 0) return messages.join(' ');
    }

    if (typeof error.error === 'string') return error.error;
    return 'Could not save movie. Please check the form and try again.';
  }

  onCancel(): void {
    this.router.navigate(['/all']);
  }
}
