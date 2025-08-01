using System.ComponentModel.DataAnnotations;

public class Customer
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [Required]
    [MaxLength(50)]
    public string MobileNumber { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; }
}
