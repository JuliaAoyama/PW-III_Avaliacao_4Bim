using System.ComponentModel.DataAnnotations;

namespace BrincaSpace.Models;

public class Brinquedo
{
    public int Id { get; set; }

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

    [StringLength(255)]
    public string? Imagem { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
