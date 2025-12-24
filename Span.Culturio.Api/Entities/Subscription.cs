using System;
using System.ComponentModel.DataAnnotations;

namespace Span.Culturio.Api.Entities
{
    public class Subscription
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int PackageId { get; set; }

        [MaxLength(100)]
        public string Name { get; set; }

        public DateTime ActiveFrom { get; set; }

        public DateTime ActiveTo { get; set; }

        [MaxLength(20)]
        public string State { get; set; } = "active";

        public int RecordedVisits { get; set; } = 0;

        public User User { get; set; }
    }
}
