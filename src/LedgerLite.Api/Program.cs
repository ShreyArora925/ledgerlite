using LedgerLite.Api.ErrorHandling;
using LedgerLite.Api.Filters;
using LedgerLite.Application;
using LedgerLite.Application.Abstractions;
using LedgerLite.Application.Accounts;
using LedgerLite.Infrastructure;
using LedgerLite.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options => options.Filters.Add<ValidationFilter>());
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();   // temporary: moves into AddInfrastructure() on Web API day
builder.Services.AddScoped<TransferService>();   // temporary: moves into AddApplication() on Web API day
builder.Services.AddOptions<TransferSettings>()
    .BindConfiguration(TransferSettings.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

var app = builder.Build();

app.UseExceptionHandler();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();


    // TEMPORARY (Step 4 check): proves DI + EF + mapping work end to end. Removed in Step 5.
    app.MapGet("/dev/accounts/{id:int}", async (int id, IAccountRepository repo, CancellationToken ct) =>
    {
        var a = await repo.GetByIdAsync(id, ct);
        return a is null
            ? Results.NotFound()
            : Results.Ok(new
            {
                a.AccountId,
                a.AccountNumber,
                AccountType = a.AccountType.ToString(),
                Status = a.Status.ToString(),
                a.Currency,
                a.Balance,
                a.CreditLimit,
                a.OpenedDate
            });
    });
}

app.MapPost("/dev/transfer", async (int from, int to, decimal amount, TransferService svc, CancellationToken ct) =>
{
    await svc.TransferAsync(from, to, amount, ct);
    return Results.Ok($"Transferred {amount} from {from} to {to}");
});

app.MapGet("/dev/customers/{id:int}", async (int id, LedgerDbContext db, CancellationToken ct) =>
{
    var c = await db.Customers
        .Include(x => x.Accounts)                       // load the related accounts too (Chapter 7)
        .FirstOrDefaultAsync(x => x.CustomerId == id, ct);

    return c is null
        ? Results.NotFound()
        : Results.Ok(new
        {
            c.CustomerId,
            c.FirstName,
            c.LastName,
            Accounts = c.Accounts.Select(a => new { a.AccountId, a.AccountNumber, a.AccountType, a.Balance })
        });
});

app.MapGet("/dev/accounts/{id:int}/details", async (int id, IAccountRepository repo, CancellationToken ct) =>
    await repo.GetDetailsAsync(id, 10, ct) is { } d ? Results.Ok(d) : Results.NotFound());

app.MapGet("/dev/accounts/{id:int}/transactions", async (int id, int page, int pageSize, IAccountRepository repo, CancellationToken ct) =>
    Results.Ok(await repo.GetTransactionsPageAsync(id, page, pageSize, ct)));

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
