import { MovieSortOrder } from "../app/services/movie-service";
import { CommentResponse } from "./comments.model";
import { MovieFilterParams } from "./movieFilter.model";

export interface MovieAdd{
    title:string,
    description:string,
    genre:string,
    releaseYear:number,
    rating:number,
    duration:string,
    posterUrl:string | null,
    movieUrl:string | null
}
export interface MovieUpdate{
    description:string,
    genre:string,
    releaseYear:number,
    rating:number,
    duration:string,
    posterUrl:string | null,
    movieUrl:string | null
}

export interface MovieResponse{
     id:number,
    title:string,
    description:string,
    genre:string,
    releaseYear:number,
    rating:number,
    duration:string,
    posterUrl:string | null,
    movieUrl:string | null,
    isPublished:boolean,
    movieComments:CommentResponse[]
}

export interface MovieCatalogQuery {
  filters: Partial<MovieFilterParams>;
  sort: MovieSortOrder;
  page: number;
  pageSize: number;
}

export interface MoviePagination {
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
}

export interface MoviePage {
  movies: MovieResponse[];
  pagination: MoviePagination;
}