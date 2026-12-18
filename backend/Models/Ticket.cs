namespace backend.Models;

public class Ticket
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = "";
    public int SiteId { get; set; }
    public string Description { get; set; } = "";

    public int StatusId { get; set; }
    public Status Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }

    public Site Site { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
    public User? AssigneeUser { get; set; }
}