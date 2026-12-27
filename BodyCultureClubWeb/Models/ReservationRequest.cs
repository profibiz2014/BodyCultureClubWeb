using System.ComponentModel.DataAnnotations;

namespace BodyCultureClubWeb.Models;

public class ReservationRequest
{
    public string? Name { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public string Date { get; set; } = string.Empty;

    [Required]
    public string Time { get; set; } = string.Empty;

    [Required]
    public string Guests { get; set; } = string.Empty;

    public string? Seating { get; set; }
    public string? Occasion { get; set; }
    public string? Dietary { get; set; }
    public string? Requests { get; set; }
    public bool Newsletter { get; set; }

    public string FullName =>
        !string.IsNullOrWhiteSpace(Name)
            ? Name.Trim()
            : $"{FirstName} {LastName}".Trim();
}
