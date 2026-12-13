import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { PlanTier } from '../../DTOs/movie.model';
import { MovieCard } from './movie-card';

describe('MovieCard', () => {
  let component: MovieCard;
  let fixture: ComponentFixture<MovieCard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MovieCard],
      providers: [provideRouter([])]
    }).compileComponents();

    fixture = TestBed.createComponent(MovieCard);
    component = fixture.componentInstance;
    component.movie = {
      id: 1,
      title: 'Movie',
      description: 'Description',
      genre: 'Drama',
      releaseYear: 2026,
      rating: 8,
      duration: '2h 00m',
      posterUrl: null,
      movieUrl: null,
      isPublished: true,
      requiredPlanTier: PlanTier.Free,
      movieComments: []
    };
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('shows the required subscription tier for paid movies', () => {
    fixture.componentRef.setInput('movie', {
      ...component.movie,
      requiredPlanTier: PlanTier.Premium
    });

    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.planTierBadge')).toBeTruthy();
    expect(fixture.nativeElement.querySelector('.planTierBadge').textContent).toContain('Premium');
  });
});
