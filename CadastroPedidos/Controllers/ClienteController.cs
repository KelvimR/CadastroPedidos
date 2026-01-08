using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CadastroPedidos.Data;
using CadastroPedidos.Domain.Entities;
using CadastroPedidos.Application.Services;
using CadastroPedidos.Application.Dtos;

namespace CadastroPedidos.Controllers
{
    public class ClienteController : Controller
    {        
        private readonly ClienteService _service;

        public ClienteController(AppDbContext context, ClienteService service)
        {
            _service = service;
        }
       
        public async Task<IActionResult> Index()
        {
            return View(_service.BuscarClientes());
        }

        [HttpGet]
        public async Task<IActionResult> IncluirCliente()
        {            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IncluirCliente([Bind("Cpf,Nome,Email")] InsereClientesDto cliente)
        {
            if (ModelState.IsValid)
            {                
                _service.InsereCliente(cliente);                
                return RedirectToAction(nameof(Index));
            }

            TempData["Sucesso"] = "Cliente incluido com sucesso!";
            return View(cliente);
        }

        [HttpGet]
        public async Task<IActionResult> EditarCliente(Guid id)
        {
            var cliente = _service.BuscarClientePorId(id);
            if (cliente == null)
                return NotFound();
            
            var dto = new AtualizaClientesDto
            {
                ClienteId = cliente.ClienteId,
                Nome = cliente.Nome,
                Email = cliente.Email,
                Cpf = cliente.Cpf,
                Ativo =  cliente.Ativo
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarCliente([Bind("ClienteId,Cpf,Nome,Email,Ativo")] AtualizaClientesDto cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            try
            {
                var sucesso = _service.AtualizaCliente(cliente);

                if (!sucesso)
                {
                    ModelState.AddModelError(string.Empty, "Cliente não localizado ou não foi possível atualizar.");
                    return View(cliente);
                }

                TempData["Sucesso"] = "Cliente atualizado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao atualizar o cliente. Tente novamente.");
                return View(cliente);
            }
        }       

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletarCliente(Guid id)
        {

            var sucesso = _service.InativarCliente(id);
            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao Inativar o cliente.");
                return View();
            }

            TempData["Sucesso"] = "Cliente inativado com sucesso!";
            return RedirectToAction(nameof(Index));

        }        
    }
}
