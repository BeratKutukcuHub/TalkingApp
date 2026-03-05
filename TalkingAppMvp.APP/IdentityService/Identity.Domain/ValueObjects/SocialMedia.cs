namespace TalkingAppMvp.APP.Identity.Domain.ValueObjects;

public class SocialMedia
{
    public string Platform { get; private set; }
    public string Url { get; private set; }

    private SocialMedia() { }

    public SocialMedia(string platform, string url)
    {
        Platform = platform;
        Url = url;
    }

    public void Update(string url)
    {
        Url = url;
    }
}
