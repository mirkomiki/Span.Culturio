namespace Span.Culturio.Api.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        // 1 user → many culture objects he administers
        public ICollection<CultureObject> CultureObjects { get; set; } = new List<CultureObject>();

        // 1 user → many subscriptions (required by Swagger)
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}
