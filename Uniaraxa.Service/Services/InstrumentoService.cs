using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public sealed class InstrumentoService(IInstrumentoRepository repository)
{
    public Task<IReadOnlyList<Instrumento>> ListAsync() => repository.ListAsync();

    public Task<Instrumento?> FindAsync(long id) => repository.FindAsync(id);

    public Task<Instrumento> CreateAsync(long id, string codigo, string categoria, string nome, int anofabricacao, decimal valor, bool disponivel) =>
        repository.CreateAsync(id, codigo.Trim(), categoria.Trim(), nome.Trim(), anofabricacao, valor, disponivel);

    public Task<bool> UpdateAsync(long id, string codigo, string categoria, string nome, int anofabricacao, decimal valor, bool disponivel) =>
        repository.UpdateAsync(id, codigo.Trim(), categoria.Trim(), nome.Trim(), anofabricacao, valor, disponivel);

    public Task<bool> DeleteAsync(long id) => repository.DeleteAsync(id);
}
