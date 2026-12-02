import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CommentAdd } from '../../DTOs/comments.model';

@Injectable({
  providedIn: 'root'
})
export class CommentService {
  private apiUrl = '/api/comments';

  constructor(private http: HttpClient) {}

  addComment(comment: CommentAdd, movieId: number, userId: string): Observable<void> {
    const params = new HttpParams()
      .set('movieId', movieId)
      .set('userId', userId);

    return this.http.post<void>(this.apiUrl, comment, { params });
  }

  deleteComment(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}