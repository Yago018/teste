namespace Uniaraxa.Domain.Entities
{
    public sealed record Instrumento(
        int Id,
        string Codigo,
        string Categoria,
        string Nome,
        int AnoFabricacao,
        decimal Valor,
        bool Disponivel
        );
}
