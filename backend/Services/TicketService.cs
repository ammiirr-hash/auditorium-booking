using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class TicketService
{
    private readonly AppDbContext _context;

    public TicketService(AppDbContext context)
    {
        _context = context;
    }

    public TicketResponse Create(CreateTicketRequest request)
    {
        var siteExists = _context.Sites.Any(x => x.Id == request.SiteId);
        if (!siteExists)
            throw new ArgumentException("Аудитория не найдена.");

        var creator = _context.Users.OrderBy(x => x.Id).FirstOrDefault();

        if (creator == null)
            throw new InvalidOperationException(
                "В базе данных нет пользователей. Добавьте пользователя в таблицу users.");

        var nextNumber = (_context.Tickets
            .Select(x => (int?)x.Number)
            .Max() ?? 999) + 1;

        var ticket = new Ticket
        {
            Number = nextNumber,
            Title = request.Title,
            SiteId = request.SiteId,
            Description = request.Description,
            Status = "New",
            CreatedAt = DateTime.Now,
            CreatedByUserId = creator.Id
        };

        _context.Tickets.Add(ticket);
        _context.SaveChanges();

        return ToResponse(ticket);
    }

    public List<TicketResponse> GetAll()
    {
        return _context.Tickets
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(ToResponse)
            .ToList();
    }

    public TicketResponse? GetById(int id)
    {
        var ticket = _context.Tickets
            .AsNoTracking()
            .FirstOrDefault(x => x.Id == id);

        return ticket == null ? null : ToResponse(ticket);
    }

    public bool Assign(int id, int userId)
    {
        var ticket = _context.Tickets.FirstOrDefault(x => x.Id == id);

        if (ticket == null)
            return false;

        if (!_context.Users.Any(x => x.Id == userId))
            return false;

        ticket.AssigneeUserId = userId;
        _context.SaveChanges();

        return true;
    }

    public string? ChangeStatus(int id, string status)
    {
        var ticket = _context.Tickets.FirstOrDefault(x => x.Id == id);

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
        _context.SaveChanges();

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