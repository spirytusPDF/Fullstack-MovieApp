export interface TmdbMovieResponse {
  id: number;
  title: string;
  overview: string;
  release_date: string | null;
  poster_path: string | null;
  vote_average: number;
  genre?: string | null;
}

export interface TmdbMovieListResponse {
  page: number;
  results: TmdbMovieResponse[];
  total_pages: number;
  total_results: number;
}

export interface TmdbMovie {
  id: number;
  title: string;
  overview: string;
  releaseDate: string | null;
  posterPath: string | null;
  voteAverage: number;
  genre?: string | null;
}

export interface TmdbMovieSearchResponse {
  page: number;
  results: TmdbMovie[];
  totalPages: number;
  totalResults: number;
}
