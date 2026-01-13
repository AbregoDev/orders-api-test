namespace orders_api;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly? Date { get; set; }

    public int UserId { get; set; }

    public virtual User User { get; set; } = null!;
}
