using Dapper;

namespace Uniaraxa.Infra.Context;

public sealed class DatabaseInitializer(DbContext context)
{
    public void Initialize()
    {
        using var connection = context.CreateConnection();
        connection.Open();

        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Instrumento (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Codigo TEXT NOT NULL,
                Categoria TEXT NOT NULL,
                Nome TEXT NOT NULL,
                AnoFabircacao INTEGER NOT NULL,
                Valor REAL INTEGER NULL,
                Disponivel BOOL NOT NULL
            );
        ");
    }
}
