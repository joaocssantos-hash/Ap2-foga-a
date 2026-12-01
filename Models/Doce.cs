namespace DoceriaApi.Models;

/// <summary>
/// Entidade principal que representa um doce no cardápio da doceria.
/// </summary>
public class Doce
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string? Sabor { get; set; }
    public decimal Preco { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string? ImagemUrl { get; set; }
}
