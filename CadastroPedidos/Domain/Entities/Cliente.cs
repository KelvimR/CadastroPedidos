namespace CadastroPedidos.Domain.Entities;

public class Cliente
{
    public Guid ClienteId { get; set; }
    public string Cpf { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public bool Ativo { get; set; }

}
