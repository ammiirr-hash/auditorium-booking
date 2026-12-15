namespace backend.Models;

public class Ticket
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = "";
    public int SiteId { get; set; }
    public string Description { get; set; } = "";
    public string Status { get; set; } = "New";
    public int? AssigneeUserId { get; set; }
}