using System;

namespace AbcFarma.Application.DTOs;

public record SyncResultDto(
    int      LogId,
    string   Status,
    int?     TotalProdutos,
    int?     PaginasConsumidas,
    DateTime IniciadoEm,
    DateTime? FinalizadoEm,
    string?  MensagemErro
);