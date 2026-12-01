namespace DoceriaApi.Dtos;

/// <summary>
/// Objeto de transferência de dados usado na entrada das requisições POST e PUT.
/// </summary>
public record DoceInputDto(
    string Nome,
    string Categoria,
    string? Sabor,
    decimal Preco,
    string Descricao,
    string? ImagemUrl = null);
