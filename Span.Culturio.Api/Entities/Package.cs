using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Span.Culturio.Api.Entities
{
    public class Package
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; }

        public int ValidDays { get; set; }

        public List<PackageCultureObject> CultureObjects { get; set; }
    }
}
