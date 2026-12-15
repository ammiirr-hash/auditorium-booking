
using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class TicketService
{
    private readonly List<Ticket> _tickets = new();
    private int _nextId = 1;

    public TicketResponse Create(CreateTicketRequest request)
    {
        var ticket = new Ticket
        {
            Id = _nextId,
            Number = 1000 + _nextId,
            Title = request.Title,
            SiteId = request.SiteId,
            Description = request.Description,
            Status = "New"
        };

        _nextId++;
        _tickets.Add(ticket);

        return ToResponse(ticket);
    }

    public List<TicketResponse> GetAll()
        => _tickets.Select(ToResponse).ToList();

    public TicketResponse? GetById(int id)
    {
        var ticket = _tickets.FirstOrDefault(x => x.Id == id);
        return ticket == null ? null : ToResponse(ticket);
    }

    public bool Assign(int id, int userId)
    {
        var ticket = _tickets.FirstOrDefault(x => x.Id == id);

        if (ticket == null)
            return false;

        ticket.AssigneeUserId = userId;
        return true;
    }

    public string? ChangeStatus(int id, string status)
    {
        var ticket = _tickets.FirstOrDefault(x => x.Id == id);

        if (ticket == null)
            return "NotFound";

        var allowedStatuses = new[]
        {
            "New",
            "InProgress",
            "Closed",
            "Cancelled"
        };

        if (!allowedStatuses.Contains(status))
            return "BadRequest";

        if (status == "InProgress" && ticket.AssigneeUserId == null)
            return "Conflict";

        ticket.Status = status;
        return null;
    }

    private static TicketResponse ToResponse(Ticket ticket)
        => new()
        {
            Id = ticket.Id,
            Number = ticket.Number,
            Title = ticket.Title,
            SiteId = ticket.SiteId,
            Description = ticket.Description,
            Status = ticket.Status,
            AssigneeUserId = ticket.AssigneeUserId
        };
}
