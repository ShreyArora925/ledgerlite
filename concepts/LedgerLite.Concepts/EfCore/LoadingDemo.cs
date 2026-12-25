using Microsoft.EntityFrameworkCore;

namespace LedgerLite.Concepts.EfCore;

public static class LoadingDemo
{
    public static async Task RunAsync()
    {
        await SeedAsync();

        Section("1. N+1: one query for authors, then ONE MORE PER AUTHOR");
        await using (var db = new ConceptsDbContext())
        {
            var authors = await db.Authors.ToListAsync();                    // 1 query
            foreach (var a in authors)
            {
                await db.Entry(a).Collection(x => x.Books).LoadAsync();      // +1 query each (explicit loading)
                Console.WriteLine($"   {a.Name}: {a.Books.Count} books");
            }
        }

        Section("2. Fix A: eager loading with Include (1 query, JOIN)");
        await using (var db = new ConceptsDbContext())
        {
            var authors = await db.Authors.Include(a => a.Books).ToListAsync();
            foreach (var a in authors)
                Console.WriteLine($"   {a.Name}: {a.Books.Count} books");
        }

        Section("3. Fix B: projection (1 query, only what we need, COUNT in SQL)");
        await using (var db = new ConceptsDbContext())
        {
            var rows = await db.Authors
                .Select(a => new { a.Name, BookCount = a.Books.Count() })
                .ToListAsync();
            foreach (var r in rows)
                Console.WriteLine($"   {r.Name}: {r.BookCount} books");
        }

        Section("4. Filtered Include: only books over $20");
        await using (var db = new ConceptsDbContext())
        {
            var authors = await db.Authors.Include(a => a.Books.Where(b => b.Price > 20)).ToListAsync();
            foreach (var a in authors)
                Console.WriteLine($"   {a.Name}: {string.Join(", ", a.Books.Select(b => b.Title))}");
        }

        Section("5. AsSplitQuery: one query per collection instead of one JOIN");
        await using (var db = new ConceptsDbContext())
        {
            var authors = await db.Authors.Include(a => a.Books).AsSplitQuery().ToListAsync();
            Console.WriteLine($"   loaded {authors.Count} authors");
        }
    }

    private static async Task SeedAsync()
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

    private static void Section(string title) => Console.WriteLine($"\n===== {title} =====");
}