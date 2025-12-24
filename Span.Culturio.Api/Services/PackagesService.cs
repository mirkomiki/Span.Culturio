using Microsoft.EntityFrameworkCore;
using Span.Culturio.Api.Data;
using Span.Culturio.Api.Entities;

namespace Span.Culturio.Api.Services
{
    public class PackagesService
    {
        private readonly ApplicationDbContext _db;

        public PackagesService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Package>> GetPackagesAsync()
        {
            return await _db.Packages
                .Include(p => p.CultureObjects)
                .ToListAsync();
        }
    }
}
