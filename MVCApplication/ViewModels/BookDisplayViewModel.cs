namespace MVCApplication.ViewModels
{
    public class BookDisplayViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string FormattedPrice { get; set; } // "$29.99"
        public string CategoryName { get; set; }
        public int YearsOld { get; set; } // Calculated
    }
}
