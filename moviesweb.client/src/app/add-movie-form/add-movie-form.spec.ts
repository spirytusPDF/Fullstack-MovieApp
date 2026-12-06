import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { Router } from '@angular/router';
import { of } from 'rxjs';
import { vi } from 'vitest';
import { UserResponse } from '../../DTOs/user.models';
import { AuthService } from '../services/auth-service';
import { MovieService } from '../services/movie-service';
import { AddMovieForm } from './add-movie-form';

describe('AddMovieForm', () => {
  let component: AddMovieForm;
  let fixture: ComponentFixture<AddMovieForm>;
  let user: ReturnType<typeof signal<UserResponse | null>>;
  let movieService: {
    suggestMovie: ReturnType<typeof vi.fn>;
    createPublishedMovie: ReturnType<typeof vi.fn>;
  };
  let router: { navigate: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    user = signal<UserResponse | null>({
      id: '1',
      login: 'test',
      email: 'test@example.com',
      roles: ['User'],
      permissions: []
    });
    movieService = {
      suggestMovie: vi.fn().mockReturnValue(of(void 0)),
      createPublishedMovie: vi.fn().mockReturnValue(of(void 0))
    };
    router = { navigate: vi.fn() };

    await TestBed.configureTestingModule({
      imports: [AddMovieForm],
      providers: [
        { provide: AuthService, useValue: { currentUser: user } },
        { provide: MovieService, useValue: movieService },
        { provide: Router, useValue: router }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AddMovieForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('submits regular users as unpublished suggestions', () => {
    component.movieForm.patchValue({
      title: 'Example',
      description: 'Example description',
      genre: 'Drama',
      duration: '2h 00m'
    });

    component.onSubmit();

    expect(movieService.suggestMovie).toHaveBeenCalledOnce();
    expect(movieService.createPublishedMovie).not.toHaveBeenCalled();
  });

  it('creates published movies for admins and managers', () => {
    user.set({
      id: '1',
      login: 'manager',
      email: 'manager@example.com',
      roles: ['Manager'],
      permissions: ['movies.publish']
    });
    component.movieForm.patchValue({
      title: 'Example',
      description: 'Example description',
      genre: 'Drama',
      duration: '2h 00m'
    });

    component.onSubmit();

    expect(movieService.createPublishedMovie).toHaveBeenCalledOnce();
    expect(movieService.suggestMovie).not.toHaveBeenCalled();
  });

  it('submits admins without the publish permission as suggestions', () => {
    user.set({
      id: '1',
      login: 'admin',
      email: 'admin@example.com',
      roles: ['Admin'],
      permissions: []
    });
    component.movieForm.patchValue({
      title: 'Example',
      description: 'Example description',
      genre: 'Drama',
      duration: '2h 00m'
    });

    component.onSubmit();

    expect(movieService.suggestMovie).toHaveBeenCalledOnce();
    expect(movieService.createPublishedMovie).not.toHaveBeenCalled();
  });
});
