using DoceriaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DoceriaApi.Data;

/// <summary>
/// Contexto do Entity Framework Core responsável pelo mapeamento e persistência no SQLite.
/// </summary>
public class ApiDbContext : DbContext
{
    public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options)
    {
    }

    public DbSet<Doce> Doces => Set<Doce>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Doce>().HasData(
            new Doce
            {
                Id = 1,
                Nome = "Bolo de Cenoura com Brigadeiro",
                Categoria = "Bolos",
                Sabor = "Chocolate",
                Preco = 18.50m,
                Descricao = "Massa fofinha de cenoura mesclada com uma generosa cobertura quente de brigadeiro artesanal.",
                ImagemUrl = "https://images.unsplash.com/photo-1578985545062-69928b1d9587?auto=format&fit=crop&w=500&q=80"
            },
            new Doce
            {
                Id = 2,
                Nome = "Brigadeiro Gourmet Belga",
                Categoria = "Brigadeiros",
                Sabor = "Chocolate Belga",
                Preco = 4.50m,
                Descricao = "Clássico brigadeiro enrolado feito com chocolate nobre belga Callebaut e confeitos crocantes.",
                ImagemUrl = "https://images.unsplash.com/photo-1541781774459-bb2af2f05b55?auto=format&fit=crop&w=500&q=80"
            },
            new Doce
            {
                Id = 3,
                Nome = "Cheesecake de Frutas Vermelhas",
                Categoria = "Tortas",
                Sabor = "Frutas Vermelhas",
                Preco = 22.00m,
                Descricao = "Base crocante de biscoito, creme suave de queijo e deliciosa calda artesanal de morango, amora e mirtilo.",
                ImagemUrl = "https://images.unsplash.com/photo-1533134242443-d4fd215305ad?auto=format&fit=crop&w=500&q=80"
            },
            new Doce
            {
                Id = 4,
                Nome = "Pudim de Leite Condensado",
                Categoria = "Sobremesas",
                Sabor = "Tradicional",
                Preco = 14.00m,
                Descricao = "Pudim lisinho, super cremoso e sem furinhos, banhado em calda de caramelo dourado.",
                ImagemUrl = "https://images.unsplash.com/photo-1551024709-8f23befc6f87?auto=format&fit=crop&w=500&q=80"
            },
            new Doce
            {
                Id = 5,
                Nome = "Brownie com Nozes e Nutella",
                Categoria = "Bolos",
                Sabor = "Nutella",
                Preco = 16.50m,
                Descricao = "Brownie com casquinha crocante e interior denso e úmido, finalizado com pedaços de nozes e Nutella.",
                ImagemUrl = "https://images.unsplash.com/photo-1606313564200-e75d5e30476c?auto=format&fit=crop&w=500&q=80"
            },
            new Doce
            {
                Id = 6,
                Nome = "Torta Holandesa Especial",
                Categoria = "Tortas",
                Sabor = "Baunilha e Chocolate",
                Preco = 19.90m,
                Descricao = "Creme holandês aveludado, cerco de biscoitos Calypso e cobertura espelhada de ganache meio amargo.",
                ImagemUrl = "https://images.unsplash.com/photo-1565958011703-44f9829ba187?auto=format&fit=crop&w=500&q=80"
            },
            new Doce
            {
                Id = 7,
                Nome = "Donut Glaceado com Frutas",
                Categoria = "Donuts",
                Sabor = "Morango",
                Preco = 11.00m,
                Descricao = "Massa leve e frita na hora, coberta com glacê rosa de morango e confeitos coloridos.",
                ImagemUrl = "https://images.unsplash.com/photo-1527515637462-cff94eecc1ac?auto=format&fit=crop&w=500&q=80"
            },
            new Doce
            {
                Id = 8,
                Nome = "Bolo no Pote Ninho com Morango",
                Categoria = "Doces no Pote",
                Sabor = "Ninho e Morango",
                Preco = 15.00m,
                Descricao = "Camadas intercaladas de bolo branco úmido, creme de leite Ninho cremoso e morangos frescos picados.",
                ImagemUrl = "https://images.unsplash.com/photo-1587314168485-3236d6710814?auto=format&fit=crop&w=500&q=80"
            },
            new Doce
            {
                Id = 9,
                Nome = "Taça Gourmet de Morango e Chantilly",
                Categoria = "Sobremesas",
                Sabor = "Morango",
                Preco = 24.50m,
                Descricao = "Taça recheada com camadas de suspiros artesanais, geleia de morango, chantilly fresco e morangos inteiros.",
                ImagemUrl = "https://images.unsplash.com/photo-1488477181946-6428a0291777?auto=format&fit=crop&w=500&q=80"
            },
            new Doce
            {
                Id = 10,
                Nome = "Cookie Recheado Red Velvet",
                Categoria = "Cookies",
                Sabor = "Red Velvet",
                Preco = 12.00m,
                Descricao = "Cookie vermelho aveludado com gotas de chocolate branco e recheio cremoso de cream cheese.",
                ImagemUrl = "https://images.unsplash.com/photo-1499636136210-6f4ee915583e?auto=format&fit=crop&w=500&q=80"
            }
        );
    }
}
