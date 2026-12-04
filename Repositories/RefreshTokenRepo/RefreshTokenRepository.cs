using Domain;
using Microsoft.EntityFrameworkCore;
using Repositories.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.RefreshTokenRepo
{
    public class RefreshTokenRepository(AppDbContext _context) : IRefreshTokenRepository
    {
        public Task AddAsync(RefreshToken refreshToken)
        {
           _context.Add(refreshToken);
            return _context.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetByHashAsync(string hash)
        {
           return await _context.RefreshTokens.FirstOrDefaultAsync(x=>x.TokenHash == hash);
        }

        public Task RevokeAsync(string hash)
        {
            var refreshToken =  _context.RefreshTokens.FirstOrDefault(x=> x.TokenHash == hash);
            if(refreshToken != null)
            {
                refreshToken.RevokeAtUtc = DateTime.UtcNow;
                _context.Update(refreshToken);
                return _context.SaveChangesAsync();
            }
            return Task.CompletedTask;
        }

        public async Task<bool> RotateToken(string oldTokenHash, string newTokenHash)
        {
            var count = await _context.RefreshTokens.Where(x => x.TokenHash == oldTokenHash
            && x.RevokeAtUtc == null && x.ExpiresAtUtc > DateTime.UtcNow)
                .ExecuteUpdateAsync(x => x.SetProperty(y => y.TokenHash, newTokenHash));

            return count > 0;
        }

        
    }
}
