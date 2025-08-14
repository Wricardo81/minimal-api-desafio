using Microsoft.EntityFrameworkCore;
using MinimalApiProject.Data;
using MinimalApiProject.Models;

var builder = WebApplication.CreateBuilder(args);

// Configuração do EF Core com SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Adiciona Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ativa Swagger no modo desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Endpoints Minimal API

// GET - Todos os produtos
app.MapGet("/produtos", async (AppDbContext db) =>
    await db.Produtos.ToListAsync());

// GET - Produto por ID
app.MapGet("/produtos/{id}", async (int id, AppDbContext db) =>
    await db.Produtos.FindAsync(id) is Produto produto
        ? Results.Ok(produto)
        : Results.NotFound("Produto não encontrado."));

// POST - Criar novo produto
app.MapPost("/produtos", async (Produto produto, AppDbContext db) =>
{
    db.Produtos.Add(produto);
    await db.SaveChangesAsync();
    return Results.Created($"/produtos/{produto.Id}", produto);
});

// PUT - Atualizar produto
app.MapPut("/produtos/{id}", async (int id, Produto produtoAtualizado, AppDbContext db) =>
{
    var produto = await db.Produtos.FindAsync(id);
    if (produto is null) return Results.NotFound("Produto não encontrado.");

    produto.Nome = produtoAtualizado.Nome;
    produto.Preco = produtoAtualizado.Preco;

    await db.SaveChangesAsync();
    return Results.Ok(produto);
});

// DELETE - Remover produto
app.MapDelete("/produtos/{id}", async (int id, AppDbContext db) =>
{
    var produto = await db.Produtos.FindAsync(id);
    if (produto is null) return Results.NotFound("Produto não encontrado.");

    db.Produtos.Remove(produto);
    await db.SaveChangesAsync();
    return Results.Ok($"Produto {produto.Nome} removido com sucesso.");
});

app.Run();
