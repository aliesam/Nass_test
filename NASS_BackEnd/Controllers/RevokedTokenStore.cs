using Microsoft.EntityFrameworkCore;
using NASS_BackEnd.Data;
using NASS_BackEnd.Models;

namespace NASS_BackEnd.Controllers
{
    public class RevokedTokenStore
    {
        private readonly ApplicationDbContext _db;

        public RevokedTokenStore(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<bool> IsRevokedAsync(string jti)
        {
            return await _db.RevokedTokens.AnyAsync(t => t.Jti == jti);
        }

        public async Task RevokeAsync(string jti)
        {
            _db.RevokedTokens.Add(new RevokedToken { Jti = jti, RevokedAt = DateTime.UtcNow });
            await _db.SaveChangesAsync();
        }
    }

}
