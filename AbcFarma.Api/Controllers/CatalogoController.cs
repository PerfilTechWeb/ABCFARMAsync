using AbcFarma.Application.Mappers;
using AbcFarma.Domain.Interface;
using AbcFarma.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbcFarma.Api.Controllers;

/// <summary>
/// Endpoint de catálogo de produtos para clientes externos.
/// Segue o mesmo formato de resposta do Webservice ABC Farma.
/// </summary>
[ApiController]
[Route("api/catalogo")]
[Tags("Catálogo")]
public class CatalogoController : ControllerBase
{
    private readonly IClienteRepository _clientes;
    private readonly IProdutoRepository _produtos;

    public CatalogoController(IClienteRepository clientes, IProdutoRepository produtos)
    {
        _clientes = clientes;
        _produtos = produtos;
    }

    /// <summary>
    /// Retorna o catálogo de produtos paginado.
    /// Autenticação feita por CNPJ/CPF do cliente cadastrado.
    /// </summary>
    /// <remarks>
    /// O formato de resposta é idêntico ao Webservice ABC Farma, permitindo integração
    /// direta por sistemas já compatíveis com aquela API.
    ///
    /// **Autenticação:** envie o campo <c>cnpj_cpf</c> no corpo da requisição.
    /// O cliente deve estar previamente cadastrado em <c>POST /api/clientes</c>.
    /// O CNPJ/CPF é normalizado automaticamente — pode ser enviado com ou sem pontuação.
    /// Exemplos aceitos: <c>34.881.401/0001-10</c> ou <c>34881401000110</c>.
    ///
    /// **Paginação:** cada página retorna até 1000 produtos. Use o campo <c>pagina</c> para navegar.
    /// </remarks>
    [HttpPost]
    [Consumes("multipart/form-data", "application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(object), 401)]
    public async Task<IActionResult> Consultar(
        [FromForm] string cnpj_cpf,
        [FromForm] int pagina = 1)
    {
        var cliente = await _clientes.AutenticarAsync(cnpj_cpf);

        if (cliente is null)
            return Unauthorized(new
            {
                data          = "null",
                status        = "error",
                error_message = "Credenciais inválidas ou cliente inativo.",
                error_code    = "auth_failed"
            });

        const int pageSize = 1000;
        var produtos      = await _produtos.GetAllAsync(pagina, pageSize);
        var total         = await _produtos.CountAsync();
        var totalPaginas  = (int)Math.Ceiling(total / (double)pageSize);

        return Ok(new
        {
            pagina,
            limit         = $"LIMIT {pageSize} OFFSET {(pagina - 1) * pageSize}",
            total_paginas = totalPaginas,
            total_itens   = total,
            total_data    = produtos.Count(),
            data          = produtos.Select(ProdutoMapper.ToDto)
        });
    }
}
