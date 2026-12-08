namespace Users.Core.DTOs;

public record UserResponse(
    Guid UserId,
    string? Email,
    string? PersonName,
    string? Gender
);