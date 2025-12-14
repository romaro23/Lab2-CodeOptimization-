namespace Lab2.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public double Price { get; set; }
        public string Category { get; set; } = null!;

        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
    //OptimizedDB
    //public class Product
    //{
    //    public int ProductID { get; set; }
    //    public string Name { get; set; } = null!;
    //    public string? Description { get; set; }
    //    public decimal Price { get; set; }  // Changed from double
    //    public int CategoryID { get; set; }  // Changed from string Category

    //    public Category Category { get; set; } = null!;
    //    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    //}
}
