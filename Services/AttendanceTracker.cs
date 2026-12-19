namespace EventEase.Services;

public sealed record EventParticipation(
    Guid SessionId,
    int EventId,
    string AttendeeName,
    string AttendeeEmail,
    DateTimeOffset RegisteredAt,
    DateTimeOffset? AttendedAt)
{
    public bool HasAttended => AttendedAt.HasValue;
}

public sealed class AttendanceTracker
{
    private readonly Dictionary<(Guid SessionId, int EventId), EventParticipation> participations = new();

    public EventParticipation Register(Guid sessionId, int eventId, string name, string email)
    {
        var key = (sessionId, eventId);
        if (participations.TryGetValue(key, out var existing))
        {
            return existing;
        }

        var participation = new EventParticipation(
            sessionId,
            eventId,
            name,
            email,
            DateTimeOffset.UtcNow,
            null);
        participations.Add(key, participation);
        return participation;
    }

    public EventParticipation? Find(Guid sessionId, int eventId) =>
        participations.TryGetValue((sessionId, eventId), out var participation)
            ? participation
            : null;

    public EventParticipation? CheckIn(Guid sessionId, int eventId)
    {
        var key = (sessionId, eventId);
        if (!participations.TryGetValue(key, out var participation))
        {
            return null;
        }

        if (!participation.HasAttended)
        {
            participation = participation with { AttendedAt = DateTimeOffset.UtcNow };
            participations[key] = participation;
        }

        return participation;
    }

    public IReadOnlyList<EventParticipation> ForSession(Guid sessionId) =>
        participations.Values
            .Where(participation => participation.SessionId == sessionId)
            .OrderBy(participation => participation.RegisteredAt)
            .ToArray();
}
