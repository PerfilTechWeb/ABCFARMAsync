using AbcFarma.Domain.Entities;
using AbcFarma.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbcFarma.Api.Controllers;

/// <summary>
/// Gerenciamento de clientes externos que consomem o catálogo de produtos.
/// </summary>
[ApiController]
[Route("api/clientes")]
[Tags("Clientes")]
public class ClientesController : ControllerBase
{
    private readonly IClienteRepository _repo;
    public ClientesController(IClienteRepository repo) => _repo = repo;

    /// <summary>
    /// Cadastra um novo cliente autorizado a consumir o endpoint de catálogo.
    /// </summary>
    /// <remarks>
    /// Após o cadastro, o cliente poderá consultar produtos em <c>POST /api/catalogo</c>
    /// usando seu CNPJ/CPF como identificação.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(object), 200)]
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

    /// <summary>
    /// Lista todos os clientes cadastrados com seu status de ativação.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> Listar()
    {
        var clientes = await _repo.ListarAsync();
        return Ok(clientes.Select(c => new
        {
            c.Id, c.Nome, c.CnpjCpf, c.Ativo, c.CriadoEm
        }));
    }
}

/// <summary>Dados para cadastro de um novo cliente.</summary>
/// <param name="Nome">Nome ou razão social do cliente.</param>
/// <param name="CnpjCpf">CNPJ ou CPF usado para autenticação no catálogo.</param>
public record CriarClienteRequest(string Nome, string CnpjCpf);
