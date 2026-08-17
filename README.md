# MVPStore

Código da palestra **"GitHub Copilot + .NET em 2026: do autocomplete ao agente que abre PR sozinho"**
MVP Conf Regional Jundiaí · 22/08/2026 · Gustavo Bellini Bigardi

---

## A ideia

Um app Blazor pequeno, com **uma regra de negócio que nenhuma IA consegue adivinhar** — e um MCP server que entrega essa regra para a IA.

A palestra inteira gira em torno de duas frases:

> A IA não erra por ser burra. Ela erra porque não tem acesso à *sua* verdade.
>
> E ler o seu código não é a mesma coisa que executar o seu código.

---

## A regra que quebra a IA

`src/MVPStore.Dominio/CalculadoraDesconto.cs` — política de desconto MVPStore v2026.2:

| | Bônus |
|---|---|
| Subtotal ≥ R$ 500 | +5% |
| Tier Bronze / Prata / Ouro | +0% / +3% / +7% |
| Primeira compra do mês | +2% |
| Por item (no máximo 5 itens) | +0,2% |
| **Contém item Perecível** | **trava tudo em 4%** ⬅ |
| Teto global | 12% |
| Arredondamento | **sempre para baixo**, em múltiplos de 0,5% |

### O par que prova o ponto

Rode o app e olhe os pedidos **3** e **4** em `/pedidos`:

| Pedido | Subtotal | Tier | Itens | Perecível | Desconto |
|---|---|---|---|---|---|
| **3** | R$ 850,00 | Ouro | 3 | **sim** | **4%** |
| **4** | R$ 850,00 | Ouro | 3 | não | **12%** |

Pedidos praticamente idênticos, desconto **3× diferente**. Pergunte a qualquer LLM qual é o desconto do pedido 3 sem dar acesso a este código: ela vai responder algo entre 10% e 15%, com toda a confiança do mundo.

---

## Rodando

```bash
dotnet test                              # 8 testes — os 3 casos da palestra
dotnet run --project src/MVPStore.Web    # http://localhost:5239/pedidos
```

## O MCP server

```bash
dotnet new mcpserver -o src/MVPStore.McpServer
```

No .NET 11 o template já vem no SDK. No .NET 10, instale uma vez:

```bash
dotnet new install Microsoft.McpServer.ProjectTemplates
```

A ferramenta está em [`src/MVPStore.McpServer/Tools/DescontoTools.cs`](src/MVPStore.McpServer/Tools/DescontoTools.cs). O ponto está numa linha só:

```csharp
=> CalculadoraDesconto.Calcular(...)   // ←── chama a regra real, não reimplementa
```

Uma verdade só, dois consumidores: o Blazor e a IA.

### Ligando no VS Code

`.vscode/mcp.json` já está configurado. **Builde antes de ligar o servidor:**

```bash
dotnet build src/MVPStore.McpServer
```

> ⚠️ O transporte stdio usa **stdout** para o JSON-RPC. Se o MSBuild imprimir qualquer coisa lá, o handshake quebra sem mensagem de erro útil. É por isso que o `mcp.json` usa `--no-build -v q` — e por isso o build tem que vir antes.

Depois, no Copilot Chat:

```
Um cliente Ouro fez um pedido de R$ 850,00, com 3 itens, sendo um deles
Perecível. É a primeira compra dele no mês. Qual o percentual de desconto?
```

Com o servidor ligado, ele chama `calcular_desconto` e responde **4%**. Sem o servidor, ele chuta.

---

## Branches

| Branch | Estado |
|---|---|
| `main` | tudo pronto, com MCP server |
| `demo-0-base` | app + testes, **sem** MCP server |
| `demo-1-autocomplete` | base com um método vazio para o Copilot completar ao vivo |
| `demo-3-alucinacao` | ponto de partida do palco (= `demo-0-base`) |
| `demo-4-mcp-final` | 🛟 paraquedas: MCP validado e funcionando |

---

## Estrutura

```
src/MVPStore.Dominio/      CalculadoraDesconto — a regra, e a única fonte de verdade
src/MVPStore.Web/          Blazor Server: /pedidos e /pedidos/{id}
src/MVPStore.McpServer/    dotnet new mcpserver + DescontoTools
tests/                     os 3 casos que sustentam a palestra
```

Sem banco de dados, de propósito: a palestra tem 40 minutos.
