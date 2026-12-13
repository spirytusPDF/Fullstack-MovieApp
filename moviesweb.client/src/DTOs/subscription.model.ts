import { PlanTier } from './movie.model';

export interface SubscriptionPlan {
  id: number;
  name: string;
  price: number | null;
  tierLevel: PlanTier;
}

export interface UserSubscription {
  planName: string;
  tierLevel: PlanTier;
  expiresAtUtc: string | null;
  isActive: boolean;
  cancelAtPeriodEnd: boolean;
}
