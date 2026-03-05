namespace TalkingAppMvp.APP.Identity.Domain.ValueObjects;

public class Address
{
    public string Country { get; private set; }
    public string City { get; private set; }
    public string? Street { get; private set; }
    public string? PostalCode { get; private set; }

    private Address() { }

    public Address(string country, string city, string? street = null, string? postalCode = null)
    {
        Country = country;
        City = city;
        Street = street;
        PostalCode = postalCode;
    }

    public void Update(string country, string city, string? street = null, string? postalCode = null)
    {
        Country = country;
        City = city;
        Street = street;
        PostalCode = postalCode;
    }
}
