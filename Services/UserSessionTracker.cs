namespace EventEase.Services;

public sealed class UserSessionTracker
{
    public Guid SessionId { get; } = Guid.NewGuid();
    public DateTimeOffset StartedAt { get; } = DateTimeOffset.UtcNow;
    public SessionAttendee? Attendee { get; private set; }

    public event Action? Changed;

    public void Identify(string name, string email)
    {
        Attendee = new SessionAttendee(name.Trim(), email.Trim());
        Changed?.Invoke();
    }
}

public sealed record SessionAttendee(string Name, string Email);
