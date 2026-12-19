using System.ComponentModel.DataAnnotations;

namespace EventEase;

public sealed class EventDetails : IValidatableObject
{
    public int Id { get; init; }

    [Required(ErrorMessage = "Enter an event name.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose an event date.")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "Enter an event location.")]
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(Name) && (Name.Trim().Length < 3 || Name.Trim().Length > 100))
        {
            yield return new ValidationResult(
                "Event names must be between 3 and 100 characters.",
                [nameof(Name)]);
        }

        if (!string.IsNullOrWhiteSpace(Location) && (Location.Trim().Length < 2 || Location.Trim().Length > 200))
        {
            yield return new ValidationResult(
                "Locations must be between 2 and 200 characters.",
                [nameof(Location)]);
        }

        if (Date is { } date && date < DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult("Choose today or a future date.", [nameof(Date)]);
        }
    }
}

public static class EventCatalog
{
    private static readonly EventDetails[] Events =
    [
        new() { Id = 1, Name = "Community Picnic", Date = new DateOnly(2027, 6, 12), Location = "Riverside Park", Description = "An afternoon of food, games, and good company." },
        new() { Id = 2, Name = "Design Meetup", Date = new DateOnly(2027, 7, 8), Location = "The Foundry", Description = "Meet local designers and share ideas over coffee." }
    ];

    private static readonly IReadOnlyDictionary<int, EventDetails> EventsById =
        Events.ToDictionary(eventDetails => eventDetails.Id);

    public static ICollection<EventDetails> All => Events;

    public static EventDetails? FindById(int id) =>
        EventsById.TryGetValue(id, out var eventDetails) ? eventDetails : null;
}

public static class EventRoutes
{
    public const string List = "/events";

    public static string Details(int eventId) => $"/events/{eventId}";

    public static string Registration(int eventId) => $"/events/{eventId}/register";
}
