using Microsoft.EntityFrameworkCore;

namespace LedgerLite.Concepts.EfCore;

public static class ChangeTrackerDemo
{
    public static async Task RunAsync()
    {
        // Fresh scratch DB every run (temporary: migrations replace this next chapter)
        await using (var setup = new ConceptsDbContext())
        {
            await setup.Database.EnsureDeletedAsync();
            await setup.Database.EnsureCreatedAsync();
        }

        int authorId;

        Section("1. Add a new entity");
        await using (var db = new ConceptsDbContext())
        {
            var author = new Author { Name = "Rohinton Mistry", Country = "Canada" };
            Show(db, author, "after new");            // Detached
            db.Authors.Add(author);
            Show(db, author, "after Add");            // Added, no SQL yet
            await db.SaveChangesAsync();              // INSERT
            Show(db, author, "after SaveChanges");    // Unchanged, Id filled
            Console.WriteLine($"   Id from IDENTITY = {author.Id}");
            authorId = author.Id;
        }

        Section("2. Load (tracked) and modify");
        await using (var db = new ConceptsDbContext())
        {
            var author = await db.Authors.SingleAsync(a => a.Id == authorId);
            Show(db, author, "after load");           // Unchanged
            author.Country = "India";
            Show(db, author, "after change");         // Modified
            var country = db.Entry(author).Property(a => a.Country);
            Console.WriteLine($"   Country: original='{country.OriginalValue}' current='{country.CurrentValue}' modified={country.IsModified}");
            Console.WriteLine($"   Name modified? {db.Entry(author).Property(a => a.Name).IsModified}");
            await db.SaveChangesAsync();              // UPDATE ... SET Country only
            Show(db, author, "after SaveChanges");    // Unchanged again
        }

        Section("3. AsNoTracking: changes are ignored");
        await using (var db = new ConceptsDbContext())
        {
            var author = await db.Authors.AsNoTracking().SingleAsync(a => a.Id == authorId);
            Show(db, author, "after load");           // Detached
            author.Country = "Mars";
            var rows = await db.SaveChangesAsync();   // no SQL
            Console.WriteLine($"   rows saved: {rows}");
        }

        Section("4. Identity map: same row, same object");
        await using (var db = new ConceptsDbContext())
        {
            var a1 = await db.Authors.SingleAsync(a => a.Id == authorId);
            var a2 = await db.Authors.SingleAsync(a => a.Id == authorId);    // SQL runs again...
            Console.WriteLine($"   a1 and a2 same object? {ReferenceEquals(a1, a2)}");
            var a3 = await db.Authors.FindAsync(authorId);                     // no SQL at all
            Console.WriteLine($"   Find returned same object? {ReferenceEquals(a1, a3)}");
        }

        Section("5. Child added through a navigation");
        await using (var db = new ConceptsDbContext())
        {
            var author = await db.Authors.SingleAsync(a => a.Id == authorId);
            author.Books.Add(new Book { Title = "A Fine Balance", Price = 24.99m });   // no db.Books.Add
            db.ChangeTracker.DetectChanges();
            Console.WriteLine(db.ChangeTracker.DebugView.ShortView);
            await db.SaveChangesAsync();              // INSERT Book with AuthorId
        }

        Section("6. Remove");
        await using (var db = new ConceptsDbContext())
        {
            var book = await db.Books.FirstAsync();
            db.Books.Remove(book);
            Show(db, book, "after Remove");           // Deleted
            await db.SaveChangesAsync();              // DELETE
            Show(db, book, "after SaveChanges");      // Detached
        }
    }

    private static void Show(ConceptsDbContext db, object entity, string label) =>
        Console.WriteLine($"   [{label}] state = {db.Entry(entity).State}");

    private static void Section(string title) =>
        Console.WriteLine($"\n===== {title} =====");
}