using Domain.Comman;
using System.ComponentModel.DataAnnotations;
public class Business : BaseEntity
{

    [Required]
    [MaxLength(100)]
    public string BusinessName { get; set; }

    [Required]
    [MaxLength(50)]
    public string MobileNumber { get; set; }

    public string Address { get; set; }

    [Required]
    public long OwnerId { get; set; }
    public Customer Owner { get; set; }


    public ICollection<ServiceRequest> ServiceRequests { get; set; }

}
