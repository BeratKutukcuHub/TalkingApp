using MediatR;
using TalkingAppMvp.APP.Message.Domain.Entities;

namespace TalkingAppMvp.APP.Message.Application.Features.Settings.Queries_Commands;

public record GetMessageSettingsQuery() : IRequest<TalkingAppMvp.APP.Message.Domain.Entities.MessageSettings>;