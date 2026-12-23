namespace StockFlow.Domain.Entities;

public enum MovementType { In = 1, Out = 2, Adjust = 3 }
public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public MovementType Type { get; set; }
    public int Quantity { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string? Reason { get; set; }
    public int? UserId { get; set; }
    public User? User { get; private set; }
}