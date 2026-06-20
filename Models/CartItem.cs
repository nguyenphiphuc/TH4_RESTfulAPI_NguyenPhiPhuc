namespace _2387701131_NguyenPhiPhuc_TH4.Models
{
    /// <summary>
    /// Đại diện cho một mục trong giỏ hàng.
    /// </summary>
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
