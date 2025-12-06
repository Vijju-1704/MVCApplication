public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public DateTime PublishedDate { get; set; }

    // Navigation property
    public Category Category { get; set; }
}