import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { vi } from 'vitest';
import { UserResponse } from '../../DTOs/user.models';
import { PlanTier } from '../../DTOs/movie.model';
import { SubscriptionService } from '../services/subscription-service';
import { AuthService } from '../services/auth-service';
import { MovieService } from '../services/movie-service';
import { AddMovieForm } from './add-movie-form';

@Component({ standalone: true, template: '' })
class AllRouteStub {}

describe('AddMovieForm', () => {
  let component: AddMovieForm;
  let fixture: ComponentFixture<AddMovieForm>;
  let user: ReturnType<typeof signal<UserResponse | null>>;
  let movieService: {
    suggestMovie: ReturnType<typeof vi.fn>;
    createPublishedMovie: ReturnType<typeof vi.fn>;
  };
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
    await TestBed.configureTestingModule({
      imports: [AddMovieForm],
      providers: [
        provideRouter([{ path: 'all', component: AllRouteStub }]),
        { provide: AuthService, useValue: { currentUser: user } },
        { provide: MovieService, useValue: movieService },
        {
          provide: SubscriptionService,
          useValue: {
            getMySubscription: vi.fn().mockReturnValue(of({
              planName: 'Free',
              tierLevel: PlanTier.Free,
              expiresAtUtc: null,
              isActive: true,
              cancelAtPeriodEnd: false
            }))
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AddMovieForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('blocks free users from submitting movie suggestions', () => {
    component.movieForm.patchValue({
      title: 'Example',
      description: 'Example description',
      genre: 'Drama',
      duration: '2h 00m'
    });
    component.isCheckingSubscription.set(false);
    component.subscriptionTier.set(PlanTier.Free);

    component.onSubmit();

    expect(movieService.suggestMovie).not.toHaveBeenCalled();
    expect(movieService.createPublishedMovie).not.toHaveBeenCalled();
    expect(component.errorMessage).toContain('Premium subscription');
  });

  it('submits Premium users as unpublished suggestions', () => {
    component.movieForm.patchValue({
      title: 'Example',
      description: 'Example description',
      genre: 'Drama',
      duration: '2h 00m'
    });
    component.isCheckingSubscription.set(false);
    component.subscriptionTier.set(PlanTier.Premium);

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
      duration: '2h 00m',
      requiredPlanTier: PlanTier.Standard
    });

    component.onSubmit();

    expect(movieService.createPublishedMovie).toHaveBeenCalledOnce();
    expect(movieService.createPublishedMovie).toHaveBeenCalledWith(
      expect.objectContaining({ requiredPlanTier: PlanTier.Standard })
    );
    expect(movieService.suggestMovie).not.toHaveBeenCalled();
  });

  it('lets admins create published movies without the publish permission', () => {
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

    expect(movieService.createPublishedMovie).toHaveBeenCalledOnce();
    expect(movieService.suggestMovie).not.toHaveBeenCalled();
  });
});
