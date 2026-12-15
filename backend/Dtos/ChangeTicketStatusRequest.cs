using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class ChangeTicketStatusRequest
{
    [Required]
    public string Status { get; set; } = "";
}