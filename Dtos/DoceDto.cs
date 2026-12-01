namespace DoceriaApi.Dtos;

/// <summary>
/// Objeto de transferência de dados retornado pela API para representar um doce.
/// </summary>
public record DoceDto(
    int Id,
    string Nome,
    string Categoria,
    string? Sabor,
    decimal Preco,
    string Descricao,
    string? ImagemUrl);
