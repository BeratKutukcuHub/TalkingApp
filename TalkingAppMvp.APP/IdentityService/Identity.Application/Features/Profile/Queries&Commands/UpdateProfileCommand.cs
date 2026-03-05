using MediatR;
using TalkingAppMvp.APP.Identity.Application.Features.Profile.Responses;
using TalkingAppMvp.APP.Identity.Domain.Enums;

namespace TalkingAppMvp.APP.Identity.Application.Features.Profile.Queries_Commands;

public record UpdateProfileCommand(
    Guid UserId,
    string? Bio,
    string? AvatarUrl,
    string? PhoneNumber,
    DateTime? DateOfBirth,
    Gender? Gender
) : IRequest<UpdateProfileResponse>;

