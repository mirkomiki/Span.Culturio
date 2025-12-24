namespace Span.Culturio.Api.Dtos
{
    // DTO for user registration
    public record RegisterUserDto(
        string FirstName,
        string LastName,
        string Email,
        string Username,
        string Password
    );

    // DTO for user login
    public record LoginDto(
        string Username,
        string Password
    );
}
