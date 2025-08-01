using Domain.Comman;
using System.ComponentModel.DataAnnotations;

public class User : BaseEntity
{


    [Required]
    [MaxLength(50)]
    public string MobileNumber { get; set; }

    [Required]
    public string PasswordHash { get; set; }

    public ICollection<Customer> Customers { get; set; }

}
