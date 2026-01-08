using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CadastroPedidos.Application.Dtos;

public class InserePedidosDto
{
    [Required(ErrorMessage = "É necessário informar o cliente.")]
    [DisplayName("Cliente")]
    public Guid ClienteId { get; set; }
    [DisplayName("Descrição do pedido")]
    public string DescricaoPedido { get; set; }
}
