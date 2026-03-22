namespace TalkingAppMvp.APP.Message.Application.DTOs;

public record UserSearchResultDto(
    Guid Id,
    string Username,
    string? DisplayName,
    string? Avatar
);