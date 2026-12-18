
using System.Security.Claims;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly TicketService _service;

    public TicketsController(TicketService service)
    {
        _service = service;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Operator")]
    public ActionResult<TicketResponse> Create(CreateTicketRequest request)
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var ticket = _service.Create(request, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = ticket.Id },
            ticket);
    }

    [HttpGet]
    public ActionResult<List<TicketResponse>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<TicketResponse> GetById(int id)
    {
        var ticket = _service.GetById(id);
        return ticket == null ? NotFound() : Ok(ticket);
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = "Admin,Operator")]
    public IActionResult Assign(int id, AssignTicketRequest request)
    {
        return _service.Assign(id, request.AssigneeUserId)
            ? Ok(_service.GetById(id))
            : NotFound();
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin,Teacher")]
    public IActionResult ChangeStatus(
        int id,
        ChangeTicketStatusRequest request)
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = _service.ChangeStatus(
            id,
            request.Status,
            userId,
            User.IsInRole("Admin"));

        if (result == "NotFound")
            return NotFound();

        if (result == "Forbidden")
            return Forbid();

        if (result == "BadRequest")
            return BadRequest(new { message = "Недопустимый статус." });

        if (result == "Conflict")
            return Conflict(new { message = "Сначала назначьте исполнителя." });

        return Ok(_service.GetById(id));
    }
}