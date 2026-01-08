using CadastroPedidos.Application.Dtos;
using CadastroPedidos.Data;
using CadastroPedidos.Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace CadastroPedidos.Application.Services;

public class ClienteService
{   
    private readonly AppDbContext _context;

    public ClienteService(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Cliente> BuscarClientes()
    {
        return _context.Clientes.ToList();
    }

    public Cliente BuscarClientePorId(Guid id)
    {
        return _context.Clientes.FirstOrDefault(c => c.ClienteId == id);
    }

    public Cliente InsereCliente(InsereClientesDto dto)
    {        
        Cliente cliente = new Cliente
        {
            ClienteId = Guid.NewGuid(),
            Nome = dto.Nome,
            Cpf = dto.Cpf,
            Email = dto.Email,
            Ativo = true
        };

        _context.Add(cliente);
        _context.SaveChanges();

        return cliente;

    }

    public bool AtualizaCliente(AtualizaClientesDto dto)
    {
        var cliente = BuscarClientePorId(dto.ClienteId);

        if (cliente == null)
            return false;

        cliente.Cpf = dto.Cpf;
        cliente.Email = dto.Email;
        cliente.Nome = dto.Nome;
        cliente.Ativo = dto.Ativo;

        _context.SaveChanges();
        return true;

    }

    public bool InativarCliente(Guid id)
    {
        var verificaCliente = BuscarClientePorId(id);
        if (verificaCliente == null)
            return false;

        verificaCliente.Ativo = false;
        _context.SaveChanges();

        return true;
    }
}
