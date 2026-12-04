using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Repositories.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Helpers
{
    public class TokenCleanupService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public TokenCleanupService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromHours(24));

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await DeleteExpiredTokensAsync(stoppingToken);
            }
        }
        private async Task DeleteExpiredTokensAsync(CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var cutoffDate = DateTime.UtcNow.AddDays(-10);

            await dbContext.RefreshTokens
                .Where(t => t.RevokeAtUtc != null && t.RevokeAtUtc <= cutoffDate)
                .ExecuteDeleteAsync(stoppingToken);
        }
    }
}
