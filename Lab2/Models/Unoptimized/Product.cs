namespace Lab2.Models.Unoptimized
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public double Price { get; set; }  // FLOAT
        public string Category { get; set; } = null!;  // NVARCHAR, not normalized

        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}


