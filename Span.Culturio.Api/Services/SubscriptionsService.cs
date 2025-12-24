using Microsoft.EntityFrameworkCore;
using Span.Culturio.Api.Data;
using Span.Culturio.Api.Dtos;
using Span.Culturio.Api.Entities;

namespace Span.Culturio.Api.Services
{
    public class SubscriptionsService
    {
        private readonly ApplicationDbContext _db;

        public SubscriptionsService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Subscription> CreateAsync(CreateSubscriptionDto dto)
        {
            var sub = new Subscription
            {
                UserId = dto.UserId,
                PackageId = dto.PackageId,
                Name = dto.Name,
                State = "active",
                ActiveFrom = DateTime.UtcNow,
                ActiveTo = DateTime.UtcNow.AddDays(30)
            };

            _db.Subscriptions.Add(sub);
            await _db.SaveChangesAsync();
            return sub;
        }

        public async Task<List<Subscription>> GetSubscriptionsAsync(int? userId)
        {
            var query = _db.Subscriptions.AsQueryable();

            if (userId.HasValue)
                query = query.Where(s => s.UserId == userId);

            return await query.ToListAsync();
        }

        public async Task TrackVisitAsync(TrackVisitDto dto)
        {
            var sub = await _db.Subscriptions.FindAsync(dto.SubscriptionId);
            if (sub == null) return;

            sub.RecordedVisits++;

            _db.Visits.Add(new Visit
            {
                SubscriptionId = dto.SubscriptionId,
                CultureObjectId = dto.CultureObjectId
            });

            await _db.SaveChangesAsync();
        }

        public async Task ActivateAsync(ActivateSubscriptionDto dto)
        {
            var sub = await _db.Subscriptions.FindAsync(dto.SubscriptionId);
            if (sub == null) return;

            sub.State = "active";
            sub.ActiveFrom = DateTime.UtcNow;
            sub.ActiveTo = DateTime.UtcNow.AddDays(30);

            await _db.SaveChangesAsync();
        }
    }
}
