using Domain.Comman;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class ServiceRequest : BaseEntity
{
    
    [Required]
    [MaxLength(200)]
    public string Title { get; set; }
    public string? Description { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? CompletedAt { get; set; }
    //=========================================

    [Required]
    public long BusinessId { get; set; }
    public Business Business { get; set; }


    [Required]
    public long CustomerRequesterId { get; set; }
    public Customer CustomerRequester { get; set; }

    [Required]
    public long BusinessOwnerId { get; set; }
    public Customer BusinessOwner { get; set; }


}
