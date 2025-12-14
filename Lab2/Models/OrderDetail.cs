namespace Lab2.Models
{
    public class OrderDetail
    {
        public int OrderDetailID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public double Discount { get; set; }
        public double TotalPrice { get; set; }

        public Order Order { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
    //OptimizedDB
    //public class OrderDetail
    //{
    //    public int OrderDetailID { get; set; }
    //    public int OrderID { get; set; }
    //    public int ProductID { get; set; }
    //    public int Quantity { get; set; }
    //    public decimal UnitPrice { get; set; }  // Changed from double
    //    public decimal Discount { get; set; }  // Changed from double, now percentage
    //    public decimal TotalPrice { get; set; }

    //    public Order Order { get; set; } = null!;
    //    public Product Product { get; set; } = null!;
    //}

}
