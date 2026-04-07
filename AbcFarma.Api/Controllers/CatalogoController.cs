using System;
using System.Linq;
using System.Threading.Tasks;
using AbcFarma.Application.Mappers;
using AbcFarma.Domain.Interface;
using AbcFarma.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbcFarma.Api.Controllers;

[ApiController]
[Route("api/catalogo")]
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
    /// Endpoint público de catálogo — mesmo formato do Webservice ABC Farma.
    /// Aceita multipart/form-data ou application/x-www-form-urlencoded.
    /// </summary>
    [HttpPost]
    [Consumes("multipart/form-data", "application/x-www-form-urlencoded")]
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
        var produtos   = await _produtos.GetAllAsync(pagina, pageSize);
        var total      = await _produtos.CountAsync();
        var totalPaginas = (int)Math.Ceiling(total / (double)pageSize);

        return Ok(new
        {
            pagina,
            limit        = $"LIMIT {pageSize} OFFSET {(pagina - 1) * pageSize}",
            total_paginas = totalPaginas,
            total_itens  = total,
            total_data   = produtos.Count(),
            data         = produtos.Select(ProdutoMapper.ToDto)
        });
    }
}
