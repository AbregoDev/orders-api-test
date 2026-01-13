namespace orders_api;

public partial class User
{
    public int Id { get; set; }

    public string? UserName { get; set; }

    public string? Role { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
