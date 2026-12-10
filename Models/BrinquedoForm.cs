using System.ComponentModel.DataAnnotations;

namespace BrincaSpace.Models;

public class BrinquedoForm
{
    [Required, StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string Marca { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Categoria { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    public DateTime DataCadastroBrinquedo { get; set; } = DateTime.Today;

    [Range(1, 5)]
    public int Avaliacao { get; set; } = 5;

    [StringLength(2000)]
    public string? Descricao { get; set; }

    public IFormFile? Imagem { get; set; }
}
