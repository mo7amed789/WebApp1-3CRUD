using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/products", async (
    AppDbContext db,
    int page = 1,
    int pageSize = 10,
    string? search = null,
    string? sortBy = "id",
    string? sortDir = "asc"
) =>
{
    if (page <= 0) page = 1;
    if (pageSize <= 0) pageSize = 10;
    if (pageSize > 50) pageSize = 50;

    var query = db.Products.AsNoTracking().AsQueryable();

    // Filtering (search by name)
    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(p => p.Name.Contains(search));
    }

    // Sorting
    bool isDesc = sortDir?.ToLower() == "desc";

    query = sortBy?.ToLower() switch
    {
        "name" => isDesc ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
        "price" => isDesc ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
        "stock" => isDesc ? query.OrderByDescending(p => p.Stock) : query.OrderBy(p => p.Stock),
        _ => isDesc ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => p.Id),
    };

    var totalCount = await query.CountAsync();

    var items = await query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return Results.Ok(new
    {
        page,
        pageSize,
        totalCount,
        totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
        items
    });
});

app.MapGet("/products/{id:int}", async (int id, AppDbContext db) =>
{
    var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    return product is null ? Results.NotFound() : Results.Ok(product);
});

app.MapPost("/products", async (Product product, AppDbContext db) =>
{
    db.Products.Add(product);
    await db.SaveChangesAsync();
    return Results.Created($"/products/{product.Id}", product);
});

app.MapPut("/products/{id:int}", async (int id, Product input, AppDbContext db) =>
{
    var product = await db.Products.FindAsync(id);
    if (product is null) return Results.NotFound();

    product.Name = input.Name;
    product.Price = input.Price;
    product.Stock = input.Stock;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/products/{id:int}", async (int id, AppDbContext db) =>
{
    var product = await db.Products.FindAsync(id);
    if (product is null) return Results.NotFound();

    db.Products.Remove(product);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
