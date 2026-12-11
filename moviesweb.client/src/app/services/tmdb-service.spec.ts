import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { TmdbService } from './tmdb-service';

describe('TmdbService', () => {
  let service: TmdbService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(TmdbService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('searches TMDB by name and page', () => {
    const result = {
      id: 11,
      title: 'The Matrix',
      overview: 'A computer hacker learns the truth.',
      release_date: '1999-03-31',
      poster_path: '/matrix.jpg',
      vote_average: 8.7
    };
    service.searchMovies('The Matrix', 2).subscribe((response) => {
      expect(response.results[0]).toEqual({
        id: 11,
        title: 'The Matrix',
        overview: 'A computer hacker learns the truth.',
        releaseDate: '1999-03-31',
        posterPath: '/matrix.jpg',
        voteAverage: 8.7,
        genre: undefined
      });
      expect(response.totalPages).toBe(3);
    });

    const request = httpTesting.expectOne((req) => req.url === '/api/tmdb/view');
    expect(request.request.params.get('name')).toBe('The Matrix');
    expect(request.request.params.get('page')).toBe('2');
    request.flush({ page: 2, results: [result], total_pages: 3, total_results: 40 });
  });

  it('loads one TMDB movie and submits its ID as a suggestion', () => {
    service.getMovie(42).subscribe((movie) => {
      expect(movie.id).toBe(42);
      expect(movie.releaseDate).toBe('2026-01-01');
      expect(movie.voteAverage).toBe(8);
    });
    httpTesting.expectOne('/api/tmdb/42').flush({
      id: 42,
      title: 'The Example',
      overview: 'An example.',
      release_date: '2026-01-01',
      poster_path: null,
      vote_average: 8
    });

    service.suggestMovie(42).subscribe();
    const request = httpTesting.expectOne((req) => req.url === '/api/tmdb/newTmdb');
    expect(request.request.method).toBe('POST');
    expect(request.request.params.get('id')).toBe('42');
    request.flush(null);
  });
});
