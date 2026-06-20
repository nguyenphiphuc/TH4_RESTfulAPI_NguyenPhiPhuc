namespace _2387701131_NguyenPhiPhuc_TH4.Models
{
    /// <summary>
    /// Đại diện cho giỏ hàng, chứa danh sách CartItem và các thao tác cơ bản.
    /// </summary>
    public class ShoppingCart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();

        /// <summary>
        /// Thêm sản phẩm vào giỏ. Nếu đã tồn tại thì cộng dồn số lượng.
        /// </summary>
        public void AddItem(CartItem item)
        {
            var existingItem = Items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                Items.Add(item);
            }
        }

        /// <summary>
        /// Xóa sản phẩm khỏi giỏ theo ProductId.
        /// </summary>
        public void RemoveItem(int productId)
        {
            Items.RemoveAll(i => i.ProductId == productId);
        }
    }
}
