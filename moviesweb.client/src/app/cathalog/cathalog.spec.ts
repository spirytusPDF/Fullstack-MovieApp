import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { EMPTY, of } from 'rxjs';
import { vi } from 'vitest';
import { UserResponse } from '../../DTOs/user.models';
import { AuthService } from '../services/auth-service';
import { MovieService } from '../services/movie-service';
import { Cathalog } from './cathalog';

describe('Cathalog', () => {
  let component: Cathalog;
  let fixture: ComponentFixture<Cathalog>;
  let user: ReturnType<typeof signal<UserResponse | null>>;
  let getMovieSuggestions: ReturnType<typeof vi.fn>;

  beforeEach(async () => {
    user = signal<UserResponse | null>(null);
    getMovieSuggestions = vi.fn().mockReturnValue(of({
      movies: [],
      pagination: {
        page: 1,
        pageSize: 6,
        totalCount: 0,
        totalPages: 1,
        hasPrevious: false,
        hasNext: false
      }
    }));

    await TestBed.configureTestingModule({
      imports: [Cathalog],
      providers: [
        { provide: AuthService, useValue: { currentUser: user } },
        {
          provide: MovieService,
          useValue: {
            catalogQuery: EMPTY,
            getMovieSuggestions
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Cathalog);
    component = fixture.componentInstance;
    fixture.detectChanges();
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('loads unpublished movies when the publish permission becomes available', async () => {
    user.set({
      id: 'manager-id',
      login: 'manager',
      email: 'manager@example.com',
      roles: ['Manager'],
      permissions: []
    });
    fixture.detectChanges();
    await fixture.whenStable();
    expect(getMovieSuggestions).not.toHaveBeenCalled();

    user.set({
      id: 'manager-id',
      login: 'manager',
      email: 'manager@example.com',
      roles: ['Manager'],
      permissions: ['movies.publish']
    });
    fixture.detectChanges();
    await fixture.whenStable();

    expect(getMovieSuggestions).toHaveBeenCalledOnce();
    expect(getMovieSuggestions).toHaveBeenCalledWith({ IsPublished: false }, 1, 6);
  });
});
