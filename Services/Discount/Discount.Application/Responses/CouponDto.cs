namespace Discount.Application.Responses;

public class CouponDto
{
    public Guid Id { get; set; }
    public string ProductId { get; set; } = null!;
    public string ProductName { get; set; } = null!;
    public string? Description { get; set; }
    public string Code { get; set; } = null!;
    public decimal Amount { get; set; }
    public int DiscountType { get; set; }
}
