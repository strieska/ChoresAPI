namespace HA.Domain;

public class ChoreLog
{
    public int Id { get; set; }

    public int ChoreId { get; set; }
    public Chore Chore { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTimeOffset DoneAt { get; set; }
    public string? Notes { get; set; }
}