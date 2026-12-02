import { HttpHeaders, provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { MovieService } from './movie-service';

describe('MovieService', () => {
  let service: MovieService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(MovieService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('loads unpublished suggestions from the suggestions endpoint', () => {
    service.getMovieSuggestions({ IsPublished: false }, 2, 6).subscribe((page) => {
      expect(page.pagination.totalCount).toBe(7);
      expect(page.pagination.page).toBe(2);
      expect(page.movies).toEqual([]);
    });

    const request = httpTesting.expectOne(
      (req) => req.url === '/api/moviesuggestions/view'
    );
    expect(request.request.params.get('IsPublished')).toBe('false');
    expect(request.request.params.get('Page')).toBe('2');
    request.flush([], {
      headers: new HttpHeaders({
        'X-Pagination': JSON.stringify({ totalCount: 7, page: 2, pageSize: 6 })
      })
    });
  });

  const movie = {
      title: 'Example',
      description: 'Example description',
      genre: 'Drama',
      releaseYear: 2026,
      rating: 8,
      duration: '2h 00m',
      posterUrl: null,
      movieUrl: null
  };

  it('submits a suggestion and publishes through the suggestions endpoint', () => {
    service.suggestMovie(movie).subscribe();
    httpTesting.expectOne({
      method: 'POST',
      url: '/api/moviesuggestions/newMovie'
    }).flush(null);

    service.publishMovie(42).subscribe();
    httpTesting.expectOne({
      method: 'POST',
      url: '/api/moviesuggestions/publish/42'
    }).flush(null);
  });

  it('creates a published movie through the movies endpoint', () => {
    service.createPublishedMovie(movie).subscribe();
    httpTesting.expectOne({
      method: 'POST',
      url: '/api/movies/newMovie'
    }).flush(null);
  });
});
