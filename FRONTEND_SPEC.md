# AbcFarma Sync — Especificação do Frontend

Stack: **React + Vite + Tailwind CSS + Axios**

Base URL da API: `https://abcfarmasync-production.up.railway.app`

---

## Tipos TypeScript

```ts
// Credenciais ABC Farma
interface CredenciaisRequest {
  cnpjCpf: string;
  senha: string;
  cnpjSh: string;
}

interface CredenciaisResponse {
  cnpjCpf: string;
  cnpjSh: string;
  atualizadoEm: string; // ISO datetime
  senhaConfigurada: boolean;
}

// Sincronização
interface SyncIniciadoResponse {
  mensagem: string;
}

interface SyncLog {
  id: number;
  iniciadoEm: string;       // ISO datetime
  finalizadoEm: string | null;
  totalProdutos: number | null;
  paginasConsumidas: number | null;
  status: 'Em andamento' | 'Sucesso' | 'Erro';
  mensagemErro: string | null;
  iniciadoPor: string;
}

// Clientes externos
interface Cliente {
  id: number;
  nome: string;
  cnpjCpf: string;
  ativo: boolean;
  criadoEm: string; // ISO datetime
}

interface CriarClienteRequest {
  nome: string;
  cnpjCpf: string;
}

// Produtos (resposta paginada)
interface ProdutosResponse {
  pagina: number;
  total_paginas: number;
  total_itens: number;
  data: Produto[];
}

interface Produto {
  idProduto: number;
  ean: string | null;
  registroAnvisa: string | null;
  ggrem: string | null;
  nome: string | null;
  descricao: string | null;
  composicao: string | null;
  qtdEmbalagem: number | null;
  pf20: number | null;   pmc20: number | null;
  pf18: number | null;   pmc18: number | null;
  pf17: number | null;   pmc17: number | null;
  pf17_5: number | null; pmc17_5: number | null;
  pf12: number | null;   pmc12: number | null;
  pf0: number | null;    pmc0: number | null;
  percentualIpi: number | null;
  dataVigencia: string | null; // "YYYY-MM-DD"
  novo: boolean | null;
  variacaoPreco: string | null;
  pf17Alc: number | null;    pmc17Alc: number | null;
  pf17_5Alc: number | null;  pmc17_5Alc: number | null;
  pf18Alc: number | null;    pmc18Alc: number | null;
  ncm: string | null;
  idTarja: string | null;
  classeTerapeutica: string | null;
  portaria344_98: string | null;
  produtoReferencia: string | null;
  cas: string | null;
  dcb: string | null;
  atcCode: string | null;
  cap: boolean | null;
  confaz87: boolean | null;
  tissTuss: string | null;
  cest: string | null;
  idFabricante: number | null;
  nomeFabricante: string | null;
  idLcct: string | null;
  descricaoLista: string | null;
  idRegimePreco: string | null;
  descricaoRegimePreco: string | null;
  idTipoProduto: string | null;
  descricaoTipoProduto: string | null;
  pf19: number | null;      pmc19: number | null;
  pf19_5: number | null;    pmc19_5: number | null;
  pf19Alc: number | null;   pmc19Alc: number | null;
  pf19_5Alc: number | null; pmc19_5Alc: number | null;
  pf20Alc: number | null;   pmc20Alc: number | null;
  pf20_5: number | null;    pmc20_5: number | null;
  pf21: number | null;      pmc21: number | null;
  pf22: number | null;      pmc22: number | null;
  pf22_5: number | null;    pmc22_5: number | null;
  pf23: number | null;      pmc23: number | null;
  atualizadoEm: string;     // ISO datetime
}
```

---

## Telas e Rotas

### 1. Configurações — `/configuracoes`

**Objetivo:** salvar as credenciais de acesso ao Webservice ABC Farma.

**Ao carregar:**
- `GET /api/configuracoes/credenciais` → preencher os campos `cnpjCpf` e `cnpjSh`; mostrar badge "Senha configurada" se `senhaConfigurada === true`

**Ao salvar:**
- `POST /api/configuracoes/credenciais` com body `CredenciaisRequest`
- Mostrar toast de sucesso ou erro

**Campos do formulário:**
| Campo | Label | Tipo |
|-------|-------|------|
| `cnpjCpf` | CNPJ / CPF | text |
| `senha` | Senha | password |
| `cnpjSh` | CNPJ Software House | text |

---

### 2. Sincronização — `/sync`

**Objetivo:** disparar a sync e acompanhar o histórico de execuções.

**Ao carregar:**
- `GET /api/status` → listar os últimos 10 logs em tabela

**Ao clicar em "Sincronizar":**
- `POST /api/sync/executar?admin=admin` → retorna 202 imediatamente
- Mostrar mensagem "Sincronização iniciada" e começar polling do status

**Polling:**
- A cada 5 segundos chamar `GET /api/status`
- Enquanto o log mais recente tiver `status === 'Em andamento'`, continuar polling
- Ao mudar para `Sucesso` ou `Erro`, parar polling e atualizar a tabela

**Botão de teste (secundário):**
- `POST /api/sync/teste?admin=admin` → não consome chamada mensal, mesmo fluxo acima

**Tabela de logs:**
| Coluna | Campo |
|--------|-------|
| # | `id` |
| Iniciado em | `iniciadoEm` (formatar: `dd/MM/yyyy HH:mm`) |
| Finalizado em | `finalizadoEm` (ou `—` se null) |
| Produtos | `totalProdutos` (ou `—`) |
| Páginas | `paginasConsumidas` (ou `—`) |
| Status | `status` (badge colorido: verde/amarelo/vermelho) |
| Erro | `mensagemErro` (truncado com tooltip) |

---

### 3. Clientes — `/clientes`

**Objetivo:** gerenciar quais CNPJs podem consumir o endpoint de catálogo.

**Ao carregar:**
- `GET /api/clientes` → listar clientes em tabela

**Formulário de cadastro:**
| Campo | Label | Tipo |
|-------|-------|------|
| `nome` | Nome / Razão Social | text |
| `cnpjCpf` | CNPJ / CPF | text |

**Ao cadastrar:**
- `POST /api/clientes` com body `CriarClienteRequest`
- Recarregar lista após sucesso

**Tabela de clientes:**
| Coluna | Campo |
|--------|-------|
| # | `id` |
| Nome | `nome` |
| CNPJ / CPF | `cnpjCpf` |
| Status | `ativo` (badge verde/cinza) |
| Cadastrado em | `criadoEm` (formatar: `dd/MM/yyyy`) |

---

## Fluxo de navegação

```
/configuracoes   →  salvar credenciais antes de sincronizar
/sync            →  disparar sync + acompanhar logs
/clientes        →  cadastrar clientes externos
```

---

## Notas de integração

- Todos os endpoints retornam JSON
- A sync retorna **202** (não 200) — tratar como sucesso
- O campo `finalizadoEm` é `null` enquanto `status === 'Em andamento'`
- Fazer polling apenas enquanto houver log em andamento — parar ao terminar
- Não há autenticação no frontend por enquanto (API é pública)
- CORS: configurar Axios com `baseURL` via variável de ambiente `VITE_API_URL`
