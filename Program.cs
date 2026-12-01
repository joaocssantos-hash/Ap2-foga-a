using DoceriaApi.Data;
using DoceriaApi.Dtos;
using DoceriaApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApiDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Aplica automaticamente as migrations pendentes ao inicializar
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
    db.Database.Migrate();
}

app.UseCors();

// Se a requisição for para a raiz e não solicitar HTML explicitamente (ex: Bruno/Postman), retorna o status JSON da API
app.Use(async (context, next) =>
{
    if (context.Request.Path == "/" && !context.Request.Headers.Accept.ToString().Contains("text/html"))
    {
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(new { mensagem = "A Doceria Gourmet API está no ar!" });
        return;
    }
    await next();
});

// Serve os arquivos estáticos do frontend da pasta wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// Endpoint de status da API
app.MapGet("/api", () => Results.Ok(new { mensagem = "A Doceria Gourmet API está no ar!" }));

// CRUD da coleção Doces com persistência no banco SQLite via EF Core
app.MapGet("/api/doces", async (ApiDbContext db) =>
{
    var doces = await db.Doces.AsNoTracking().OrderBy(d => d.Id).ToListAsync();
    var resposta = doces.Select(doce => ToDto(doce));
    return Results.Ok(resposta);
});

app.MapGet("/api/doces/{id:int}", async (int id, ApiDbContext db) =>
{
    var doce = await db.Doces.FindAsync(id);
    return doce is null
        ? Results.NotFound(new { mensagem = "Doce não encontrado." })
        : Results.Ok(ToDto(doce));
});

app.MapPost("/api/doces", async (DoceInputDto entrada, ApiDbContext db) =>
{
    if (ValidarEntrada(entrada) is { } erro)
        return erro;

    var doce = new Doce
    {
        Nome = entrada.Nome.Trim(),
        Categoria = entrada.Categoria.Trim(),
        Sabor = string.IsNullOrWhiteSpace(entrada.Sabor) ? null : entrada.Sabor.Trim(),
        Preco = entrada.Preco,
        Descricao = entrada.Descricao.Trim(),
        ImagemUrl = string.IsNullOrWhiteSpace(entrada.ImagemUrl) ? null : entrada.ImagemUrl.Trim()
    };

    db.Doces.Add(doce);
    await db.SaveChangesAsync();

    return Results.Created($"/api/doces/{doce.Id}", ToDto(doce));
});

app.MapPut("/api/doces/{id:int}", async (int id, DoceInputDto entrada, ApiDbContext db) =>
{
    var doce = await db.Doces.FindAsync(id);
    if (doce is null)
        return Results.NotFound(new { mensagem = "Doce não encontrado." });

    if (ValidarEntrada(entrada) is { } erro)
        return erro;

    doce.Nome = entrada.Nome.Trim();
    doce.Categoria = entrada.Categoria.Trim();
    doce.Sabor = string.IsNullOrWhiteSpace(entrada.Sabor) ? null : entrada.Sabor.Trim();
    doce.Preco = entrada.Preco;
    doce.Descricao = entrada.Descricao.Trim();
    doce.ImagemUrl = string.IsNullOrWhiteSpace(entrada.ImagemUrl) ? null : entrada.ImagemUrl.Trim();

    await db.SaveChangesAsync();

    return Results.Ok(ToDto(doce));
});

app.MapDelete("/api/doces/{id:int}", async (int id, ApiDbContext db) =>
{
    var doce = await db.Doces.FindAsync(id);
    if (doce is null)
        return Results.NotFound(new { mensagem = "Doce não encontrado." });

    db.Doces.Remove(doce);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.Run();

// Funções auxiliares de validação e mapeamento
static IResult? ValidarEntrada(DoceInputDto entrada)
{
    if (string.IsNullOrWhiteSpace(entrada.Nome))
        return Results.BadRequest(new { mensagem = "O nome do doce é obrigatório." });

    if (string.IsNullOrWhiteSpace(entrada.Categoria))
        return Results.BadRequest(new { mensagem = "A categoria é obrigatória." });

    if (entrada.Preco <= 0)
        return Results.BadRequest(new { mensagem = "O preço deve ser maior que zero." });

    if (string.IsNullOrWhiteSpace(entrada.Descricao))
        return Results.BadRequest(new { mensagem = "A descrição é obrigatória." });

    return null;
}

static DoceDto ToDto(Doce doce) => new(
    doce.Id,
    doce.Nome,
    doce.Categoria,
    doce.Sabor,
    doce.Preco,
    doce.Descricao,
    string.IsNullOrWhiteSpace(doce.ImagemUrl)
        ? "https://images.unsplash.com/photo-1578985545062-69928b1d9587?auto=format&fit=crop&w=500&q=80"
        : doce.ImagemUrl);
