using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.RefreshTokenRepo
{
    public interface IRefreshTokenRepository
    {
        public Task AddAsync(RefreshToken refreshToken);
        public Task<RefreshToken?> GetByHashAsync(string hash);
        public Task<bool> RotateToken(string oldTokenHash, string newTokenHash);
        public Task RevokeAsync(string hash);

        
    }
}
