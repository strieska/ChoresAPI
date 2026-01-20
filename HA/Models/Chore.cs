namespace HA.Models;

public class Chore
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    
    public string? Description { get; set; }

    public int Days { get; set; }

    public bool IsActive { get; set; } = true;

}
