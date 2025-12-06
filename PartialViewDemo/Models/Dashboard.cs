namespace PartialViewDemo.Models
{
    public class Dashboard
    {
        public List<Product> Products { get; set; }
        public List<Customer> Customers { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
