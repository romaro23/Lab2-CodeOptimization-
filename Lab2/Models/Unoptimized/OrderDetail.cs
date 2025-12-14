namespace Lab2.Models.Unoptimized
{
    public class OrderDetail
    {
        public int OrderDetailID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }  // FLOAT
        public double Discount { get; set; }  // FLOAT
        public double TotalPrice { get; set; }  // Stored value

        public Order Order { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}


