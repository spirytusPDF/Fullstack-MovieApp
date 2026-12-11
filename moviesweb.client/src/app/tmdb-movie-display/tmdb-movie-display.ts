import { Component, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TmdbMovie } from '../../DTOs/tmdb-movie.model';
import { TmdbService } from '../services/tmdb-service';

@Component({
  imports: [DecimalPipe, RouterLink],
  selector: 'app-tmdb-movie-display',
  standalone: true,
  styleUrl: './tmdb-movie-display.css',
  templateUrl: './tmdb-movie-display.html',
})
export class TmdbMovieDisplay {
  private readonly route = inject(ActivatedRoute);
  private readonly tmdbService = inject(TmdbService);

  movie = signal<TmdbMovie | null>(null);
  isLoading = signal(true);
  errorMessage = signal<string | null>(null);
  isSubmittingSuggestion = signal(false);
  suggestionError = signal<string | null>(null);
  suggestionSubmitted = signal(false);
  private movieId = 0;

  constructor() {
    this.route.paramMap.subscribe((params) => {
      const id = Number(params.get('id'));
      if (!Number.isSafeInteger(id) || id < 1) {
        this.movie.set(null);
        this.errorMessage.set('Invalid TMDB movie ID.');
        this.isLoading.set(false);
        return;
      }

      this.movieId = id;
      this.movie.set(null);
      this.loadMovie();
    });
  }

  loadMovie(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);
    this.tmdbService.getMovie(this.movieId).subscribe({
      next: (movie: TmdbMovie) => {
        this.movie.set(movie);
        this.isLoading.set(false);
      },
      error: (error: unknown) => {
        console.error('Error fetching TMDB movie:', error);
        this.errorMessage.set('Could not load this TMDB movie. Please try again.');
        this.isLoading.set(false);
      }
    });
  }

  suggestMovie(): void {
    if (this.isSubmittingSuggestion() || this.suggestionSubmitted()) return;

    this.isSubmittingSuggestion.set(true);
    this.suggestionError.set(null);
    this.tmdbService.suggestMovie(this.movieId).subscribe({
      next: () => {
        this.isSubmittingSuggestion.set(false);
        this.suggestionSubmitted.set(true);
      },
      error: (error: unknown) => {
        console.error('Error suggesting TMDB movie:', error);
        this.suggestionError.set('Could not add this movie to suggestions. It may already have been submitted; please try again later.');
        this.isSubmittingSuggestion.set(false);
      }
    });
  }
}
