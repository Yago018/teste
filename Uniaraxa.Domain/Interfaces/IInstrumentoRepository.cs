using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IInstrumentoRepository

{
    Task<IReadOnlyList<Instrumento>> ListAsync();
    Task<Instrumento?> FindAsync(long id);
    Task<Instrumento> CreateAsync(long id, string codigo, string categoria, string nome, int anofabricacao, decimal valor, bool disponivel);
    Task<bool> UpdateAsync(long id, string codigo, string categoria, string nome, int anofabricacao, decimal valor, bool disponivel);
    Task<bool> DeleteAsync(long id);
}
