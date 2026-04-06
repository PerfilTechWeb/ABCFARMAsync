using System;
using System.Linq;
using System.Threading.Tasks;
using AbcFarma.Application.Mappers;
using AbcFarma.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AbcFarma.Domain.Interface;

namespace AbcFarma.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoRepository _repo;
    public ProdutosController(IProdutoRepository repo) => _repo = repo;

    [HttpGet]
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