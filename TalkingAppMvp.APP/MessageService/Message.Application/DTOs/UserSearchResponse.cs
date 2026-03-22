namespace TalkingAppMvp.APP.Message.Application.DTOs;

public record UserSearchResponse(
    List<UserSearchResultDto> Users
);