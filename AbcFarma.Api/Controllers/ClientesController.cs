using System;
using System.Linq;
using System.Threading.Tasks;
using AbcFarma.Domain.Entities;
using AbcFarma.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbcFarma.Api.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly IClienteRepository _repo;
    public ClientesController(IClienteRepository repo) => _repo = repo;

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarClienteRequest request)
    {
        var cliente = await _repo.CriarAsync(new Cliente
        {
            Nome     = request.Nome,
            CnpjCpf  = request.CnpjCpf,
            Ativo    = true,
            CriadoEm = DateTime.UtcNow
        });

        return Ok(new { cliente.Id, cliente.Nome, cliente.CnpjCpf, cliente.Ativo, cliente.CriadoEm });
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var clientes = await _repo.ListarAsync();
        return Ok(clientes.Select(c => new
        {
            c.Id, c.Nome, c.CnpjCpf, c.Ativo, c.CriadoEm
        }));
    }
}

public record CriarClienteRequest(string Nome, string CnpjCpf);
