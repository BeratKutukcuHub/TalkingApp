namespace TalkingAppMvp.App.Shared.Infrastructure.Configuration;

public class RabbitMqConfiguration
{
    public string Host { get; set; } = string.Empty;
    public ushort Port { get; set; } = 5672;
    public string VirtualHost { get; set; } = "/";
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int RetryCount { get; set; } = 3;
    public int RetryInterval { get; set; } = 5;
}
