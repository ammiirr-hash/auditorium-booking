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

    public TicketResponse Create(CreateTicketRequest request, int creatorUserId)
    {
        var siteExists = _context.Sites.Any(x => x.Id == request.SiteId);

        if (!siteExists)
            throw new ArgumentException("Аудитория не найдена.");

        var creator = _context.Users.FirstOrDefault(x => x.Id == creatorUserId);

        if (creator == null)
            throw new InvalidOperationException("Пользователь не найден.");

        var newStatus = _context.Statuses.First(x => x.Code == "New");

        var nextNumber = (_context.Tickets
            .Select(x => (int?)x.Number)
            .Max() ?? 999) + 1;

        var ticket = new Ticket
        {
            Number = nextNumber,
            Title = request.Title,
            SiteId = request.SiteId,
            Description = request.Description,
            StatusId = newStatus.Id,
            Status = newStatus,
            CreatedAt = DateTime.Now,
            CreatedByUserId = creatorUserId
        };

        _context.Tickets.Add(ticket);
        _context.SaveChanges();

        return GetById(ticket.Id)!;
    }

    public List<TicketResponse> GetAll()
    {
        return _context.Tickets
            .AsNoTracking()
            .Include(x => x.Status)
            .Include(x => x.Site)
            .Include(x => x.AssigneeUser)
            .OrderBy(x => x.Id)
            .Select(ToResponse)
            .ToList();
    }

    public TicketResponse? GetById(int id)
    {
        var ticket = _context.Tickets
            .AsNoTracking()
            .Include(x => x.Status)
            .Include(x => x.Site)
            .Include(x => x.AssigneeUser)
            .FirstOrDefault(x => x.Id == id);

        return ticket == null ? null : ToResponse(ticket);
    }

    public bool Assign(int id, int userId)
    {
        var ticket = _context.Tickets.FirstOrDefault(x => x.Id == id);

        if (ticket == null || !_context.Users.Any(x => x.Id == userId))
            return false;

        ticket.AssigneeUserId = userId;
        _context.SaveChanges();

        return true;
    }

    public string? ChangeStatus(
        int id,
        string status,
        int currentUserId,
        bool isAdmin)
    {
        var ticket = _context.Tickets.FirstOrDefault(x => x.Id == id);

        if (ticket == null)
            return "NotFound";

        if (!isAdmin && ticket.AssigneeUserId != currentUserId)
            return "Forbidden";

        var targetStatus = _context.Statuses
            .FirstOrDefault(x => x.Code == status);

        if (targetStatus == null)
            return "BadRequest";

        if (status == "InProgress" && ticket.AssigneeUserId == null)
            return "Conflict";

        ticket.StatusId = targetStatus.Id;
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
            SiteName = ticket.Site.Name,
            Description = ticket.Description,
            Status = ticket.Status.Code,
            AssigneeUserId = ticket.AssigneeUserId,
            AssigneeName = ticket.AssigneeUser?.FullName
        };
}