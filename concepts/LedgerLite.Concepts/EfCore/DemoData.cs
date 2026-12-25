namespace LedgerLite.Concepts.EfCore;

public static class DemoData
{
    /// <summary>Drops and recreates the concepts DB with 3 authors and 4 books.</summary>
    public static async Task ResetAsync()
    {
        await using var db = new ConceptsDbContext();
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
        db.Authors.AddRange(
            new Author
            {
                Name = "Rohinton Mistry",
                Country = "Canada",
                Books = [new() { Title = "A Fine Balance", Price = 24.99m }, new() { Title = "Family Matters", Price = 18.50m }]
            },
            new Author
            {
                Name = "Margaret Atwood",
                Country = "Canada",
                Books = [new() { Title = "The Testaments", Price = 29.00m }]
            },
            new Author
            {
                Name = "R. K. Narayan",
                Country = "India",
                Books = [new() { Title = "Malgudi Days", Price = 12.00m }]
            });
        await db.SaveChangesAsync();
    }
}