
using System.ComponentModel.DataAnnotations;
using Models;

public class User
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(100)]
    public string BusinessName { get; set; }

    [Required]
    [MaxLength(50)]
    public string MobileNumber { get; set; }

    [Required]
    public string PasswordHash { get; set; }

    public ICollection<ServiceRequest> ServiceRequests { get; set; }
    public ICollection<Customer> Customers { get; set; }
}
