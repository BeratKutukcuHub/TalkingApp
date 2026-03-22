using MediatR;
using TalkingAppMvp.APP.Message.Application.DTOs;

namespace TalkingAppMvp.APP.Message.Application.Features.Message.Queries_Commands;

public class GetFlaggedMessagesQuery : IRequest<List<MessageDto>>
{
}