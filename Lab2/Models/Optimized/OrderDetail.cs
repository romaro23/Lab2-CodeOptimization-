namespace Lab2.Models.Optimized
{
    public class OrderDetail
    {
        public int OrderDetailID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }  // Changed from double
        public decimal Discount { get; set; }  // Changed from double, percentage
        public decimal TotalPrice { get; set; }  // Computed column

        public Order Order { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}


