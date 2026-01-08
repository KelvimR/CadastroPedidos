using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CadastroPedidos.Application.Dtos;

public class InsereClientesDto
{
    [Required(ErrorMessage = "O CPF é obrigatório.")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "CPF deve ter 11 dígitos.")]
    [DisplayName("CPF")]
    public string Cpf { get; set; }


    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string Nome { get; set; }
    
    [Required(ErrorMessage = "O Email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Email inválido.")]
    public string Email { get; set; }

    public bool Ativo { get; set; }
}
