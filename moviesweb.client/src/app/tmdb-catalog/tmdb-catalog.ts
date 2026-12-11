import { Component, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TmdbMovie, TmdbMovieSearchResponse } from '../../DTOs/tmdb-movie.model';
import { TmdbService } from '../services/tmdb-service';

@Component({
  imports: [DecimalPipe, FormsModule, RouterLink],
  selector: 'app-tmdb-catalog',
  standalone: true,
  styleUrl: './tmdb-catalog.css',
  templateUrl: './tmdb-catalog.html',
})
export class TmdbCatalog {
  private readonly tmdbService = inject(TmdbService);

  searchQuery = '';
  movies = signal<TmdbMovie[]>([]);
  isLoading = signal(false);
  errorMessage = signal<string | null>(null);
  currentPage = signal(1);
  totalPages = signal(0);
  totalResults = signal(0);
  hasSearched = signal(false);

  searchMovies(page = 1): void {
    const name = this.searchQuery.trim();
    if (!name) {
      this.movies.set([]);
      this.hasSearched.set(false);
      this.errorMessage.set(null);
      this.totalPages.set(0);
      this.totalResults.set(0);
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set(null);
    this.hasSearched.set(true);
    this.movies.set([]);
    if (page === 1) this.currentPage.set(1);
    this.tmdbService.searchMovies(name, page).subscribe({
      next: (data: TmdbMovieSearchResponse) => {
        this.movies.set(data.results);
        this.currentPage.set(data.page);
        this.totalPages.set(data.totalPages);
        this.totalResults.set(data.totalResults);
        this.isLoading.set(false);
      },
      error: (error: unknown) => {
        console.error('Error searching TMDB movies:', error);
        this.errorMessage.set('Could not search TMDB movies. Please try again.');
        this.isLoading.set(false);
      }
    });
  }

  goToPage(page: number): void {
    if (page >= 1 && page <= this.totalPages() && page !== this.currentPage()) {
      this.searchMovies(page);
    }
  }
}
