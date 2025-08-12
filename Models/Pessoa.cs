using System.ComponentModel.DataAnnotations;

namespace FormsBlazor.Models
{
  public class Pessoa
  {
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(50, ErrorMessage = "O nome não pode ter mais de 50 caracteres.")]
    public string? Nome { get; set; }

    [Required(ErrorMessage = "O email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido!")]
    public string? Email { get; set; }

    [Range(18, 100, ErrorMessage = "A idade deve ser entre 18 e 100 anos")]
    public int? Idade { get; set; }
  }
}