namespace CadastroPedidos.Domain.Entities;

public class Pedido
{
    public Guid PedidoId{ get; set; }
    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; }
    public string DescricaoPedido { get; set; }
    public bool StatusPedido { get; set; }
}
