using System.ComponentModel.DataAnnotations;

namespace BrincaSpace.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Senha { get; set; } = string.Empty;

    // Campo existente na tabela Usuarios do projeto-base do professor.
    public int NivelPermissao { get; set; } = 1;

    public DateTime DataCadastro { get; set; } = DateTime.Now;

    public ICollection<Brinquedo> Brinquedos { get; set; } = new List<Brinquedo>();
}
