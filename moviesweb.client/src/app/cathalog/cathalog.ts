import { Component, computed, DestroyRef, effect, inject, signal } from '@angular/core';
import { MovieCard } from '../movie-card/movie-card';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { EMPTY, catchError, debounceTime, switchMap, tap } from 'rxjs';
import { MoviePage, MovieResponse } from '../../DTOs/movie.model';
import { MovieService } from '../services/movie-service';
import { AuthService } from '../services/auth-service';

@Component({
  imports: [MovieCard],
  standalone:true,
  selector: 'app-cathalog',
  styleUrl: './cathalog.css',
  templateUrl: './cathalog.html',
})
export class Cathalog {
  private movieService = inject(MovieService);
  private authService = inject(AuthService);
  private destroyRef = inject(DestroyRef);
  canPublishMovies = computed(() =>
    this.authService.currentUser()?.permissions.includes('movies.publish') ?? false
  );
  movies = signal<MovieResponse[]>([]);
  isLoading = signal<boolean>(true);
  errorMessage: string | null = null;
  currentPage = signal(1);
  pageSize = signal(6);
  totalCount = signal(0);
  totalPages = signal(1);
  hasPrevious = signal(false);
  hasNext = signal(false);
  unpublishedMovies = signal<MovieResponse[]>([]);
  isLoadingUnpublished = signal(false);
  unpublishedErrorMessage = signal<string | null>(null);
  unpublishedPage = signal(1);
  unpublishedTotalCount = signal(0);
  unpublishedTotalPages = signal(1);
  unpublishedHasPrevious = signal(false);
  unpublishedHasNext = signal(false);
  publishingMovieId = signal<number | null>(null);
  publishErrorMessage = signal<string | null>(null);
  private readonly unpublishedPageSize = 6;
  pageNumbers = computed(() => {
    const total = this.totalPages();
    const current = this.currentPage();
    const start = Math.max(1, Math.min(current - 2, total - 4));
    const end = Math.min(total, start + 4);
    return Array.from({ length: end - start + 1 }, (_, index) => start + index);
  });
  private hasLoadedUnpublishedMovies = false;
  private readonly loadUnpublishedMoviesWhenAuthorized = effect(() => {
    if (!this.canPublishMovies()) {
      this.hasLoadedUnpublishedMovies = false;
      return;
    }

    if (this.hasLoadedUnpublishedMovies) return;
    this.hasLoadedUnpublishedMovies = true;
    this.loadUnpublishedMovies();
  });

  ngOnInit(): void {
    this.movieService.catalogQuery.pipe(
      debounceTime(250),
      tap(() => {
        this.isLoading.set(true);
        this.errorMessage = null;
      }),
      switchMap(({ filters, sort, page, pageSize }) => {
        return this.movieService.getFilteredMovies(filters, page, pageSize, sort).pipe(
          tap((data: MoviePage) => {
            this.movies.set(data.movies);
            this.currentPage.set(data.pagination.page);
            this.pageSize.set(data.pagination.pageSize);
            this.totalCount.set(data.pagination.totalCount);
            this.totalPages.set(data.pagination.totalPages);
            this.hasPrevious.set(data.pagination.hasPrevious);
            this.hasNext.set(data.pagination.hasNext);
            this.isLoading.set(false);
          }),
          catchError((err: unknown) => {
            console.error('Error fetching movies:', err);
            this.errorMessage = 'Failed to load movies. Please try again later.';
            this.isLoading.set(false);
            return EMPTY;
          })
        );
      })
    ).pipe(takeUntilDestroyed(this.destroyRef)).subscribe();

  }

  loadMovies(): void {
    this.movieService.refreshCatalog();
  }

  goToPage(page: number): void {
    if (page >= 1 && page <= this.totalPages() && page !== this.currentPage()) {
      this.movieService.setPage(page);
    }
  }

  loadUnpublishedMovies(page = this.unpublishedPage()): void {
    this.isLoadingUnpublished.set(true);
    this.unpublishedErrorMessage.set(null);

    this.movieService.getMovieSuggestions(
      { IsPublished: false },
      page,
      this.unpublishedPageSize
    ).subscribe({
      next: (data: MoviePage) => {
        this.unpublishedMovies.set(data.movies);
        this.unpublishedPage.set(data.pagination.page);
        this.unpublishedTotalCount.set(data.pagination.totalCount);
        this.unpublishedTotalPages.set(data.pagination.totalPages);
        this.unpublishedHasPrevious.set(data.pagination.hasPrevious);
        this.unpublishedHasNext.set(data.pagination.hasNext);
        this.isLoadingUnpublished.set(false);
      },
      error: (error: unknown) => {
        console.error('Error fetching unpublished movies:', error);
        this.unpublishedErrorMessage.set('Failed to load unpublished movies. Please try again.');
        this.isLoadingUnpublished.set(false);
      }
    });
  }

  goToUnpublishedPage(page: number): void {
    if (
      page >= 1 &&
      page <= this.unpublishedTotalPages() &&
      page !== this.unpublishedPage()
    ) {
      this.loadUnpublishedMovies(page);
    }
  }

  publishMovie(movieId: number): void {
    if (this.publishingMovieId() !== null) return;

    this.publishingMovieId.set(movieId);
    this.publishErrorMessage.set(null);
    this.movieService.publishMovie(movieId).subscribe({
      next: () => {
        this.publishingMovieId.set(null);
        this.movieService.refreshCatalog();
        const page = this.unpublishedMovies().length === 1 && this.unpublishedPage() > 1
          ? this.unpublishedPage() - 1
          : this.unpublishedPage();
        this.loadUnpublishedMovies(page);
      },
      error: (error: unknown) => {
        console.error('Error publishing movie:', error);
        this.publishErrorMessage.set('Could not publish movie. Please try again.');
        this.publishingMovieId.set(null);
      }
    });
  }
}
