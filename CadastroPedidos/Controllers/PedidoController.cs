using CadastroPedidos.Application.Dtos;
using CadastroPedidos.Application.Enums;
using CadastroPedidos.Application.Services;
using CadastroPedidos.Data;
using CadastroPedidos.Domain.Entities;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CadastroPedidos.Controllers
{
    public class PedidoController : Controller
    {
        private readonly PedidoService _service;
        private readonly ClienteService _clienteService;

        public PedidoController(PedidoService service, ClienteService clienteService)
        {
            _service = service;
            _clienteService = clienteService;
        }
        
        public async Task<IActionResult> Index()
        {
            return View(_service.BuscarPedidos());
        }

        [HttpGet]
        public async Task<IActionResult> IncluirPedido()
        {
            var clientesAtivos = _clienteService.BuscarClientes()
                                                .Where(c => c.Ativo)
                                                .ToList();
            
            ViewBag.ClientesAtivos = new SelectList(clientesAtivos, "ClienteId", "Nome");

            return View();

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IncluirPedido([Bind("ClienteId,DescricaoPedido")] InserePedidosDto pedido)
        {
            if (ModelState.IsValid)
            {                
                var resultado = _service.InserePedidos(pedido);                                
                switch (resultado)
                {
                    case InserirPedidoResultado.Sucesso:
                        TempData["Sucesso"] = "Pedido inserido com sucesso!";
                        return RedirectToAction("Index");
                    case InserirPedidoResultado.ClienteNaoEncontrado:
                        ModelState.AddModelError(string.Empty, "Cliente não encontrado.");
                        break;
                    case InserirPedidoResultado.ClienteInativo:
                        ModelState.AddModelError(string.Empty, "Cliente está inativo.");
                        break;
                    case InserirPedidoResultado.DescricaoInvalida:
                        ModelState.AddModelError(string.Empty, "Descrição do pedido inválida.");
                        break;
                }
                
                return View(pedido);
            }
            return View(pedido);
        }

        [HttpGet]
        public async Task<IActionResult> EditarPedido(Guid id)
        {
            var pedido = _service.BuscarPedidoPorId(id);
            if (pedido == null)
                return NotFound();

            var dto = new AtualizaPedidosDto
            {
                PedidoId = pedido.PedidoId,
                DescricaoPedido = pedido.DescricaoPedido,
                StatusPedido = pedido.StatusPedido
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarPedido([Bind("PedidoId,DescricaoPedido, StatusPedido")] AtualizaPedidosDto pedido)
        {
            
            if (!ModelState.IsValid)
            {
                return View(pedido);
            }

            try
            {
                var sucesso = _service.AtualizaPedidos(pedido);

                if (!sucesso)
                {
                    ModelState.AddModelError(string.Empty, "pedido não localizado ou não foi possível atualizar.");
                    return View(pedido);
                }

                TempData["Sucesso"] = "Pedido atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao atualizar o pedido. Tente novamente.");
                return View(pedido);
            }


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletarPedido(Guid id)
        {
            var sucesso = _service.DeletarPedido(id);
            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao cancelar o pedido.");
                return View();
            }

            TempData["Sucesso"] = "Pedido cancelado com sucesso!";
            return RedirectToAction(nameof(Index));
        }        
    }
}
