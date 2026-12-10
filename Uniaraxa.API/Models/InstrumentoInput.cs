using System.ComponentModel.DataAnnotations;

namespace Uniaraxa.API.Models;

public sealed class InstrumentoInput
{
    [Required(ErrorMessage = "Informe o Codigo.")]
    public string Codigo { get; init; } = string.Empty;

    [Required(ErrorMessage = "Informe o Categoria.")]
    public string Categoria { get; init; } = string.Empty;

    [Required(ErrorMessage = "Informe o Nome.")]
    public string Nome { get; init; } = string.Empty;

    [Required(ErrorMessage = "Informe o Ano de Fabricação.")]
    public int AnoFabricacao { get; init; }

    [Required(ErrorMessage = "Informe o Valor.")]
    public decimal Valor { get; init; }

    [Required(ErrorMessage = "Informe se está disponivel.")]
    public bool Disponivel { get; init; }

}
