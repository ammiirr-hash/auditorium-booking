
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly TicketService _service;

    public TicketsController(TicketService service)
    {
        _service = service;
    }

    [HttpPost]
    public ActionResult<TicketResponse> Create(CreateTicketRequest request)
    {
        var ticket = _service.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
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
    public IActionResult Assign(int id, AssignTicketRequest request)
    {
        return _service.Assign(id, request.AssigneeUserId)
            ? Ok(_service.GetById(id))
            : NotFound();
    }

    [HttpPatch("{id:int}/status")]
    public IActionResult ChangeStatus(int id, ChangeTicketStatusRequest request)
    {
        var result = _service.ChangeStatus(id, request.Status);

        if (result == "NotFound")
            return NotFound();

        if (result == "BadRequest")
            return BadRequest(new { message = "Недопустимый статус." });

        if (result == "Conflict")
            return Conflict(new { message = "Сначала назначьте исполнителя." });

        return Ok(_service.GetById(id));
    }
}
