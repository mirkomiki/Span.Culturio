using Microsoft.EntityFrameworkCore;
using Span.Culturio.Api.Data;
using Span.Culturio.Api.Entities;

namespace Span.Culturio.Api.Services
{
    public class UsersService
    {
        private readonly ApplicationDbContext _db;

        public UsersService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<(List<User>, int)> GetUsersAsync(int pageIndex, int pageSize)
        {
            var total = await _db.Users.CountAsync();

            var users = await _db.Users
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (users, total);
        }

        public async Task<User?> GetUserAsync(int id)
        {
            return await _db.Users.FindAsync(id);
        }
    }
}
