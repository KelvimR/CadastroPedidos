using CadastroPedidos.Application.Dtos;
using CadastroPedidos.Application.Enums;
using CadastroPedidos.Data;
using CadastroPedidos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CadastroPedidos.Application.Services;

public class PedidoService
{
    private readonly AppDbContext _context;
    private readonly ClienteService _service;
    public PedidoService(AppDbContext context, ClienteService service)
    {
        _context = context;
        _service = service;
    }

    public IEnumerable<Pedido> BuscarPedidos()
    {
        return _context.Pedidos
            .Include(c => c.Cliente)
            .ToList();
    }

    public Pedido BuscarPedidoPorId(Guid id)
    {
        return _context.Pedidos.FirstOrDefault(c => c.PedidoId == id);
    }

    public InserirPedidoResultado InserePedidos(InserePedidosDto dto)
    {
        var cliente = _service.BuscarClientePorId(dto.ClienteId);
        if (cliente == null)
            return InserirPedidoResultado.ClienteNaoEncontrado;

        if (!cliente.Ativo)
            return InserirPedidoResultado.ClienteInativo;

        if (string.IsNullOrEmpty(dto.DescricaoPedido))
            return InserirPedidoResultado.DescricaoInvalida;

        Pedido pedidos = new Pedido
        {
            ClienteId = dto.ClienteId,
            DescricaoPedido = dto.DescricaoPedido,
            StatusPedido = true
        };

        _context.Add(pedidos);
        _context.SaveChanges();

        return InserirPedidoResultado.Sucesso;
    }

    public bool AtualizaPedidos(AtualizaPedidosDto dto)
    {
        var verificapedido = BuscarPedidoPorId(dto.PedidoId);
        if (verificapedido == null)
            return false;

        verificapedido.DescricaoPedido = dto.DescricaoPedido;
        verificapedido.StatusPedido = dto.StatusPedido;

        _context.SaveChanges();

        return true;

    }

    public bool DeletarPedido(Guid id)
    {
        var verificaPedido = BuscarPedidoPorId(id);
        if (verificaPedido == null)
            return false;

        verificaPedido.StatusPedido = false;
        _context.SaveChanges();

        return true;
    }

}
