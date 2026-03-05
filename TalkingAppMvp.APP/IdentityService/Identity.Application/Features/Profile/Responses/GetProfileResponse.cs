using TalkingAppMvp.APP.Identity.Domain.Enums;

namespace TalkingAppMvp.APP.Identity.Application.Features.Profile.Responses;

public record GetProfileResponse(
    Guid Id,
    Guid UserId,
    string? Bio,
    string? AvatarUrl,
    string? PhoneNumber,
    DateTime? DateOfBirth,
    Gender? Gender,
    AddressDto? Address,
    List<SocialMediaDto> SocialMedias,
    DateTime CreatedAt
);

public record AddressDto(string Country, string City, string? Street, string? PostalCode);
public record SocialMediaDto(string Platform, string Url);

