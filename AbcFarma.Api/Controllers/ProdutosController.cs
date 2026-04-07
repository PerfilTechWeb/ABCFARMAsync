using AbcFarma.Application.Mappers;
using AbcFarma.Domain.Interface;
using AbcFarma.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbcFarma.Api.Controllers;

/// <summary>
/// Consulta de produtos sincronizados da tabela ABC Farma.
/// </summary>
[ApiController]
[Route("api/produtos")]
[Tags("Produtos")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoRepository _repo;
    public ProdutosController(IProdutoRepository repo) => _repo = repo;

    /// <summary>
    /// Retorna a lista paginada de produtos sincronizados.
    /// </summary>
    /// <param name="page">Número da página (começa em 1).</param>
    /// <param name="pageSize">Quantidade de registros por página (máximo 5000).</param>
    [HttpGet]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> Get(
        [FromQuery] int page     = 1,
        [FromQuery] int pageSize = 1000)
    {
        if (pageSize > 5000) pageSize = 5000;

        var produtos = await _repo.GetAllAsync(page, pageSize);
        var total    = await _repo.CountAsync();

        return Ok(new
        {
            pagina        = page,
            total_paginas = (int)Math.Ceiling(total / (double)pageSize),
            total_itens   = total,
            data          = produtos.Select(ProdutoMapper.ToDto)
        });
    }
}
