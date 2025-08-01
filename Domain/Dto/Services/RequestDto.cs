using Domain.Comman;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class RequestDto
{
    [Required]
    public long businessOwnerId { get; set; }
    [Required]
    public long customerRequesterId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; }
    public string? Description { get; set; }
}
