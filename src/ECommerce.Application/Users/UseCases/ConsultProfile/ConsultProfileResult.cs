namespace ECommerce.Application.Users.UseCases.ConsultProfile;

using ECommerce.Domain.Users.Enums;

public record ConsultProfileResult(
    Guid Id,
    string Name,
    string Email,
    Role Role,
    Status Status
);