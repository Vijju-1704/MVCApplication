namespace PartialViewsDemo.Models
{
    public class Dashboard
    {
        public List<Product> Products { get; set; } = new();
        public List<Customer> Customers { get; set; } = new();
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
