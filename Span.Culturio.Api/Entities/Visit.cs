using System;

namespace Span.Culturio.Api.Entities
{
    public class Visit
    {
        public int Id { get; set; }

        public int SubscriptionId { get; set; }

        public int CultureObjectId { get; set; }

        public DateTime VisitTime { get; set; } = DateTime.UtcNow;
    }
}
