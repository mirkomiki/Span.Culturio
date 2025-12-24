using Microsoft.EntityFrameworkCore;
using Span.Culturio.Api.Data;
using Span.Culturio.Api.Dtos;
using Span.Culturio.Api.Entities;

namespace Span.Culturio.Api.Services
{
    public class CultureObjectsService
    {
        private readonly ApplicationDbContext _db;

        public CultureObjectsService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<CultureObject> CreateAsync(CreateCultureObjectDto dto)
        {
            var obj = new CultureObject
            {
                Name = dto.Name,
                ContactEmail = dto.ContactEmail,
                Address = dto.Address,
                ZipCode = dto.ZipCode,
                City = dto.City,
                AdminUserId = dto.AdminUserId
            };

            _db.CultureObjects.Add(obj);
            await _db.SaveChangesAsync();

            return obj;
        }

        public async Task<List<CultureObject>> GetAllAsync()
        {
            return await _db.CultureObjects.ToListAsync();
        }

        public async Task<CultureObject?> GetByIdAsync(int id)
        {
            return await _db.CultureObjects.FindAsync(id);
        }
    }
}
