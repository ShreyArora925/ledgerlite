namespace LedgerLite.Concepts.EfCore;

// Concepts-only entity: plain public setters on purpose, to keep demos short
public sealed class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Country { get; set; } = "";
    public List<Book> Books { get; set; } = [];
}