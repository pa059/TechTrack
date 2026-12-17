namespace TechTrack.Web.Models;

public sealed class BusinessContact
{
    public string? Owner { get; set; }
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Street { get; set; }
    public string? PostalCode { get; set; }
    public string City { get; set; } = "Mühldorf am Inn";
    public string? OpeningHours { get; set; }

    public string Town => $"{PostalCode} {City}".Trim();
    public string? PhoneLink => string.IsNullOrWhiteSpace(Phone)
        ? null : "tel:" + Phone.Replace(" ", "");

    public string? Directions => string.IsNullOrWhiteSpace(Street) || string.IsNullOrWhiteSpace(City)
        ? null : "https://www.google.com/maps/dir/?api=1&destination="
            + Uri.EscapeDataString($"{Street}, {Town}, Deutschland");
}
