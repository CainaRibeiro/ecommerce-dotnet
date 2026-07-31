namespace ECommerce.Api.Contracts.Users.ConsultProfile;

public record ConsultProfileResponse(
    Guid Id,
    string Name,
    string Email,
    string Role,
    string Status
);