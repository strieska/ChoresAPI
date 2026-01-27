namespace HA.Models;

public class ChoreLog
{
    public int Id { get; set; }

    public int ChoreId { get; set; }

    public int UserId { get; set; }

    public DateTimeOffset DoneAt { get; set; }
    public string? Notes { get; set; }
}