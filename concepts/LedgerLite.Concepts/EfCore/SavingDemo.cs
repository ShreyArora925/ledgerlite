using Microsoft.EntityFrameworkCore;

namespace LedgerLite.Concepts.EfCore;

public static class SavingDemo
{
    public static async Task RunAsync()
    {
        await DemoData.ResetAsync();

        int bookId, bookId2, authorId;
        await using (var db = new ConceptsDbContext())
        {
            var books = await db.Books.AsNoTracking().OrderBy(b => b.Id).Take(2).ToListAsync();
            (bookId, bookId2, authorId) = (books[0].Id, books[1].Id, books[0].AuthorId);
        }

        Section("1. Connected: load, change, save → UPDATE only Price");
        await using (var db = new ConceptsDbContext())
        {
            var book = await db.Books.SingleAsync(b => b.Id == bookId);
            book.Price = 26.00m;
            await db.SaveChangesAsync();
        }

        Section("2. Disconnected Update(): EVERY column overwritten");
        await using (var db = new ConceptsDbContext())
        {
            // Pretend an API request only sent Id + Price (no Title)
            var fromClient = new Book { Id = bookId2, Price = 19.00m, AuthorId = authorId };
            db.Books.Update(fromClient);                        // no SELECT; all properties Modified
            await db.SaveChangesAsync();                        // UPDATE AuthorId, Price, Title(!)
        }
        await PrintBookAsync(bookId2);                          // Title is now ''

        Section("3. Disconnected, targeted: Attach + mark ONE property");
        await using (var db = new ConceptsDbContext())
        {
            var stub = new Book { Id = bookId, Price = 28.00m };
            db.Books.Attach(stub);                              // tracked as Unchanged, no SQL
            db.Entry(stub).Property(b => b.Price).IsModified = true;
            await db.SaveChangesAsync();                        // UPDATE Price only
        }
        await PrintBookAsync(bookId);                           // Title untouched

        Section("4. Delete without loading: stub + Remove");
        await using (var db = new ConceptsDbContext())
        {
            db.Books.Remove(new Book { Id = bookId2 });          // Remove attaches it as Deleted
            await db.SaveChangesAsync();                        // DELETE, no SELECT before it
        }

        Section("5. ExecuteUpdate: one UPDATE, no loading, tracker bypassed");
        await using (var db = new ConceptsDbContext())
        {
            var tracked = await db.Books.SingleAsync(b => b.Id == bookId);
            var rows = await db.Books
                .Where(b => b.AuthorId == authorId)
                .ExecuteUpdateAsync(s => s.SetProperty(b => b.Price, b => b.Price * 1.10m));
            Console.WriteLine($"   rows updated: {rows}");
            Console.WriteLine($"   tracked object still says {tracked.Price}  ← stale");
        }
        await PrintBookAsync(bookId);                           // DB has the new price

        Section("6. ExecuteDelete: one DELETE, nothing loaded");
        await using (var db = new ConceptsDbContext())
        {
            var deleted = await db.Books.Where(b => b.Price < 15).ExecuteDeleteAsync();
            Console.WriteLine($"   rows deleted: {deleted}");
        }
    }

    private static async Task PrintBookAsync(int id)
    {
        await using var db = new ConceptsDbContext();
        var b = await db.Books.AsNoTracking().SingleAsync(x => x.Id == id);
        Console.WriteLine($"   DB now → Id={b.Id}  Title='{b.Title}'  Price={b.Price}");
    }

    private static void Section(string title) => Console.WriteLine($"\n===== {title} =====");
}