namespace HA.Models;

public sealed class LogChoreEntry
{
    public int ChoreId { get; init; }
    public int UserId { get; init; }
    public DateTimeOffset? DoneAt { get; init; }
    public string? Notes { get; init; }
}