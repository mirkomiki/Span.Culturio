using System.ComponentModel.DataAnnotations;

namespace Span.Culturio.Api.Entities
{
    public class CultureObject
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(255)]
        public string ContactEmail { get; set; }

        [MaxLength(250)]
        public string Address { get; set; }

        public int ZipCode { get; set; }

        [MaxLength(250)]
        public string City { get; set; }

        public int AdminUserId { get; set; }
    }
}
