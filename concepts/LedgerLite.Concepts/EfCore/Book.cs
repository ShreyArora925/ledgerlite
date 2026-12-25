namespace LedgerLite.Concepts.EfCore;

public sealed class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
    public int AuthorId { get; set; }             // FK, found by convention
    public Author Author { get; set; } = null!;   // navigation back; null! = "EF will fill it"
}