using System.ComponentModel.DataAnnotations.Schema;

namespace SecondHandMvc.Models;

/// <summary>收货地址</summary>
public class Address
{
    public int Id { get; set; }

    [ForeignKey(nameof(User))]
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    public string ReceiverName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Detail { get; set; } = "";
    public bool IsDefault { get; set; } = false;
}
