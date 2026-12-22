using Microsoft.EntityFrameworkCore;
using ProductApiDemo.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connection = builder.Configuration
    .GetConnectionString("Products")
    ?? throw new InvalidOperationException(
        "Products connection string is missing.");

builder.Services.AddDbContext<ProductContext>(
    options => options.UseSqlite(connection));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
