using System.ComponentModel.DataAnnotations;

namespace CadastroPedidos.Application.Dtos;

public class AtualizaPedidosDto
{
    public Guid ClienteId { get; set; } 
    public Guid PedidoId { get; set; }

    [Required(ErrorMessage = "A descrição do pedido obrigatório.")]
    public string DescricaoPedido { get; set; }
    public bool StatusPedido { get; set; }
}
