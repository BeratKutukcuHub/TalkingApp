using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Identity.Domain.Enums;
using TalkingAppMvp.APP.Identity.Domain.ValueObjects;

namespace TalkingAppMvp.APP.Identity.Domain.Entities;

public class Profile : AggregateRoot
{
    public Guid UserId { get; private set; }
    public User User { get; private set; }
    public string? Bio { get; private set; }
    public string? AvatarUrl { get; private set; }
    public string? PhoneNumber { get; private set; }
    public DateTime? DateOfBirth { get; private set; }
    public Gender? Gender { get; private set; }
    public Address? Address { get; private set; }
    public ICollection<SocialMedia> SocialMedias { get; private set; } = new List<SocialMedia>();

    public Profile(Guid userId, string? bio = null, string? avatarUrl = null, string? phoneNumber = null)
    {
        UserId = userId;
        Bio = bio;
        AvatarUrl = avatarUrl;
        PhoneNumber = phoneNumber;
    }

    public void UpdateBio(string? bio)
    {
        Bio = bio;
    }

    public void UpdateAvatar(string? avatarUrl)
    {
        AvatarUrl = avatarUrl;
    }

    public void UpdatePhoneNumber(string? phoneNumber)
    {
        PhoneNumber = phoneNumber;
    }

    public void UpdateDateOfBirth(DateTime? dateOfBirth)
    {
        DateOfBirth = dateOfBirth;
    }

    public void UpdateGender(Gender? gender)
    {
        Gender = gender;
    }

    public void UpdateAddress(Address? address)
    {
        Address = address;
    }

    public void AddSocialMedia(SocialMedia socialMedia)
    {
        SocialMedias.Add(socialMedia);
    }

    public void RemoveSocialMedia(string platform)
    {
        var socialMedia = SocialMedias.FirstOrDefault(sm => sm.Platform == platform);
        if (socialMedia != null)
        {
            SocialMedias.Remove(socialMedia);
        }
    }

    public void ClearSocialMedias()
    {
        SocialMedias.Clear();
    }
}
