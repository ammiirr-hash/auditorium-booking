using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class CreateTicketRequest
{
    [Required]
    [StringLength(80, MinimumLength = 5)]
    public string Title { get; set; } = "";

    [Range(1, int.MaxValue)]
    public int SiteId { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 10)]
    public string Description { get; set; } = "";
}