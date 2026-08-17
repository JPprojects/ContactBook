using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ContactsEditor.Models;

/// <summary>
/// Represents a single contact record. Property names are mapped explicitly
/// so the shape matches the supplied contacts.json exactly (camelCase keys),
/// regardless of the JsonSerializerOptions the caller uses.
/// </summary>
public class Contact
{
    [JsonPropertyName("name")]
    [Required(ErrorMessage = "Name is required")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("street")]
    [Required(ErrorMessage = "Street is required")]
    public string Street { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    [Required(ErrorMessage = "Phone is required")]
    [RegularExpression(@"^\(\d{3}\)\s\d{3}-\d{4}$", ErrorMessage = "Use format (123) 456-7890")]
    public string Phone { get; set; } = string.Empty;

    [JsonPropertyName("age")]
    [Range(0, 130, ErrorMessage = "Age must be between 0 and 130")]
    public int Age { get; set; }

    /// <summary>Client-only identity so the UI can track a row through edits/re-sorts. Not persisted.</summary>
    [JsonIgnore]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public Contact Clone() => new()
    {
        Id = Id,
        Name = Name,
        Street = Street,
        Email = Email,
        Phone = Phone,
        Age = Age
    };
}
