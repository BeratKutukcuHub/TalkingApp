using MediatR;
using TalkingAppMvp.APP.Identity.Application.Features.Profile.Responses;

namespace TalkingAppMvp.APP.Identity.Application.Features.Profile.Queries_Commands;

public record CreateProfileCommand(Guid UserId) : IRequest<CreateProfileResponse>;

