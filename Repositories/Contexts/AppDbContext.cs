using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Repositories.RoleSeeding;
using Repositories.RoleSeeding.SeedConfiguration;


namespace Repositories.Contexts
{

    public class AppDbContext : IdentityDbContext<User, Role, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<MovieComment> Comments { get; set; }
        public DbSet<MovieSession> Sessions { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new UserRoleConfiguration());

            //seeding plans
            modelBuilder.Entity<SubscriptionPlan>().HasData(
        new SubscriptionPlan
        {
            Id = 1,
            Name = "Free",
            TierLevel = PlanTier.Free,
            Price = 0,
            PriceId = null
        },
        new SubscriptionPlan
        {
            Id = 2,
            Name = "Standard",
            TierLevel = PlanTier.Standard,
            Price = 5,
            PriceId = "price_1UlsDjJnlNi8bdy7so8DN4uW"
        },
        new SubscriptionPlan
        {
            Id = 3,
            Name = "Premium",
            TierLevel = PlanTier.Premium,
            Price = 10,
            PriceId = "price_1UlsEUJnlNi8bdy7fP5Md4fk"
        }
    );


            //todo Add fluent apis for subscription plans

            //refreshTokens
            modelBuilder.Entity<RefreshToken>().HasIndex(r => r.TokenHash).IsUnique();

            //user
            modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
            modelBuilder.Entity<User>()
            .HasIndex(u => u.Login)
            .IsUnique();
            modelBuilder.Entity<User>()
            .HasOne(u => u.Plan)
            .WithMany()
            .HasForeignKey(u => u.PlanId)
            .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<User>()
                .Property(u => u.StripeSubscriptionId)
                .HasMaxLength(100);
            //movieSession
            modelBuilder.Entity<MovieSession>()
            .HasOne(m => m.Movie)
            .WithMany(m => m.Sessions)
            .HasForeignKey(m => m.MovieId)
            .OnDelete(DeleteBehavior.Cascade);



            //comment
            modelBuilder.Entity<MovieComment>()
            .HasOne(c => c.movie)
            .WithMany(m => m.MovieComments)
            .HasForeignKey(c => c.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MovieComment>()
            .HasOne(c => c.user)
            .WithMany(u => u.MovieComments)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);



        }

    }

}
