using Domain.Comman;
using System.ComponentModel.DataAnnotations;
public class Customer : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
    [Required]
    [MaxLength(50)]
    public string MobileNumber { get; set; }
    public ICollection<ServiceRequest> CreatedServiceRequests { get; set; }
    public ICollection<ServiceRequest> BusinessServiceRequests { get; set; }
    public ICollection<Business> OwnedBusinesses { get; set; }
    public long UserId { get; set; }
    public User User { get; set; }
}
