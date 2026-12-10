using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public sealed class InstrumentoRepository(DbContext context) : IInstrumentoRepository
{
    public async Task<IReadOnlyList<Instrumento>> ListAsync()
    {
        using var connection = context.CreateConnection();
        const string sql = """
        SELECT Id, Codigo, Categoria, Nome, AnoFabricacao, Valor, Disponivel
        FROM Instrumento
        ORDER BY Id;
        """;

        return (await connection.QueryAsync<Instrumento>(sql)).AsList();
    }

    public async Task<Instrumento?> FindAsync(long id)
    {
        using var connection = context.CreateConnection();
        const string sql = """
        SELECT Id, Codigo, Categoria, Nome, AnoFabricacao, Valor, Disponivel
        FROM Instrumento
        WHERE Id = @Id;
        """;

        return await connection.QuerySingleOrDefaultAsync<Instrumento>(sql, new { Id = id });
    }

    public async Task<Instrumento> CreateAsync(long id, string codigo, string categoria, string nome, int anofabricacao, decimal valor, bool disponivel)
    {
        using var connection = context.CreateConnection();
        const string sql = """
        INSERT INTO Instrumento (Id, Codigo, Categoria, Nome, AnoFabricacao, Valor, Disponivel)
        VALUES (@Codigo, @Categoria, @Nome, @AnoFabricacao, @Valor, @Disponivel)
        RETURNING Id, Codigo, Categoria, Nome, AnoFabricacao, Valor, Disponivel;
        """;

        return await connection.QuerySingleAsync<Instrumento>(
          sql, new { Id = id, Codigo = codigo, Categoria = categoria, Nome = nome, AnoFabricacao = anofabricacao, Valor = valor });
    }

    public async Task<bool> UpdateAsync(long id, string codigo, string categoria, string nome, int anofabricacao, decimal valor, bool disponivel)
    {
        using var connection = context.CreateConnection();
        const string sql = """
        UPDATE Instrumento
        SET Codigo = @Codigo, Categoria =@Categoria, Nome = @Nome, AnoFabricacao = @AnoFabricacao, Valor = @Valor, Disponivel = @Disponivel
        WHERE Id = @Id;
        """;

        var affectedRows = await connection.ExecuteAsync(
            sql, new { Id = id, Codigo = codigo, Categoria = categoria, Nome = nome, AnoFabricacao = anofabricacao, Valor = valor });
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        using var connection = context.CreateConnection();
        const string sql = "DELETE FROM Instrumento WHERE Id = @Id;";
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }
}