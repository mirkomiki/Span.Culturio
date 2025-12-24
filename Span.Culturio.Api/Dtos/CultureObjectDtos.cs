namespace Span.Culturio.Api.Dtos
{
    // DTO for creating a culture object (institution)
    public record CreateCultureObjectDto(
        string Name,
        string ContactEmail,
        string Address,
        int ZipCode,
        string City,
        int AdminUserId
    );
}
