import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';
import {
  TmdbMovie,
  TmdbMovieListResponse,
  TmdbMovieResponse,
  TmdbMovieSearchResponse
} from '../../DTOs/tmdb-movie.model';

@Injectable({
  providedIn: 'root'
})
export class TmdbService {
  private readonly apiUrl = '/api/tmdb';
  private readonly http = inject(HttpClient);

  searchMovies(name: string, page = 1): Observable<TmdbMovieSearchResponse> {
    const params = new HttpParams()
      .set('name', name)
      .set('page', page);
    return this.http.get<TmdbMovieListResponse>(`${this.apiUrl}/view`, { params }).pipe(
      map((response) => ({
        page: response.page,
        results: response.results.map((movie) => this.mapMovie(movie)),
        totalPages: response.total_pages,
        totalResults: response.total_results
      }))
    );
  }

  getMovie(id: number): Observable<TmdbMovie> {
    return this.http.get<TmdbMovieResponse>(`${this.apiUrl}/${id}`).pipe(
      map((movie) => this.mapMovie(movie))
    );
  }

  suggestMovie(id: number): Observable<void> {
    const params = new HttpParams().set('id', id);
    return this.http.post<void>(`${this.apiUrl}/newTmdb`, null, { params });
  }

  private mapMovie(movie: TmdbMovieResponse): TmdbMovie {
    return {
      id: movie.id,
      title: movie.title,
      overview: movie.overview,
      releaseDate: movie.release_date,
      posterPath: movie.poster_path,
      voteAverage: movie.vote_average,
      genre: movie.genre
    };
  }
}
