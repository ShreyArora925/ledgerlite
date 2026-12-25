using Microsoft.EntityFrameworkCore;

namespace LedgerLite.Concepts.EfCore;

public static class QueryingDemo
{
    public static async Task RunAsync()
    {
        // Fresh DB + sample data
        await using (var setup = new ConceptsDbContext())
        {
            await setup.Database.EnsureDeletedAsync();
            await setup.Database.EnsureCreatedAsync();
            setup.Authors.AddRange(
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
            await setup.SaveChangesAsync();
        }

        await using var db = new ConceptsDbContext();

        Section("A. IQueryable: filter runs in SQL");
        IQueryable<Book> q = db.Books.Where(b => b.Price > 20);
        var expensive = await q.ToListAsync();
        Console.WriteLine($"   got {expensive.Count} books");

        Section("B. IEnumerable: ALL rows come back, filter runs in C#");
        IEnumerable<Book> e = db.Books;                    // same DbSet, typed as IEnumerable
        var expensive2 = e.Where(b => b.Price > 20).ToList();
        Console.WriteLine($"   got {expensive2.Count} books");

        Section("C. Deferred execution: building is not running");
        var query = db.Books.Where(b => b.Price > 10);     // no SQL yet
        Console.WriteLine("   query built, nothing sent yet");
        var count = await query.CountAsync();             // SQL #1
        var list = await query.ToListAsync();             // SQL #2
        Console.WriteLine($"   count={count}, list={list.Count}");

        Section("D. Composing a query step by step");
        string? country = "Canada";
        IQueryable<Author> authors = db.Authors;
        if (country is not null) authors = authors.Where(a => a.Country == country);
        authors = authors.OrderBy(a => a.Name);
        foreach (var a in await authors.ToListAsync())
            Console.WriteLine($"   {a.Name}");

        Section("E. Untranslatable C# method → EF throws");
        try
        {
            await db.Books.Where(b => IsBargain(b)).ToListAsync();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"   ERROR: {ex.Message[..120]}...");
        }
        var bargains = (await db.Books.Where(b => b.Price < 30).ToListAsync())   // SQL filter first
                       .Where(IsBargain)                                         // then C# in memory
                       .ToList();
        Console.WriteLine($"   bargains: {bargains.Count}");
    }

    private static bool IsBargain(Book b) => b.Price < 15;

    private static void Section(string title) => Console.WriteLine($"\n===== {title} =====");
}