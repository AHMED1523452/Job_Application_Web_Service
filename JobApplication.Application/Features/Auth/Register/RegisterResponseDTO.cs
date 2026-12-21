
namespace JobApplication.Application.Features.Auth.DTOs
{
    public sealed record RegisterResponseDTO(string Id, string FullName, string Email, string AccessToken, string RefreshToken);
}
