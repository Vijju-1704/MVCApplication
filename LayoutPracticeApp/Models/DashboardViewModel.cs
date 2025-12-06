using System.Collections.Generic;

namespace LayoutPracticeApp.Models
{
    public class DashboardViewModel
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Product> Products { get; set; } = new();
    }
}
