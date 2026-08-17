using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using MVPStore.Dominio;

/// <summary>
/// Expõe a política de desconto da MVPStore como ferramentas de IA.
///
/// O ponto da palestra está na linha que chama CalculadoraDesconto.Calcular:
/// a ferramenta NÃO reimplementa a regra — ela chama exatamente o mesmo
/// método que o Blazor chama. Uma verdade só, dois consumidores.
/// </summary>
internal class DescontoTools
{
    private readonly RepositorioPedidos _repositorio = new();

    [McpServerTool(Name = "calcular_desconto")]
    [Description("""
        Calcula o percentual de desconto OFICIAL da MVPStore (política interna v2026.2).
        Use SEMPRE esta ferramenta para qualquer pergunta sobre desconto da MVPStore.
        Nunca calcule manualmente: a política tem tetos e arredondamento não-óbvios
        que não podem ser deduzidos.
        """)]
    public decimal CalcularDesconto(
        [Description("Subtotal do pedido, em reais")] decimal subtotal,
        [Description("Tier do cliente: Bronze, Prata ou Ouro")] string tier,
        [Description("Se é a primeira compra do cliente no mês")] bool primeiraCompraDoMes,
        [Description("Quantidade de itens no pedido")] int quantidadeDeItens,
        [Description("Se o pedido contém algum item da categoria Perecível")] bool contemPerecivel)
        => CalculadoraDesconto.Calcular(          // ←── A LINHA DA PALESTRA
               subtotal,
               Enum.Parse<Tier>(tier, ignoreCase: true),
               primeiraCompraDoMes,
               quantidadeDeItens,
               contemPerecivel);

    [McpServerTool(Name = "consultar_pedido")]
    [Description("""
        Consulta um pedido real da MVPStore pelo id e devolve subtotal, tier do cliente,
        se contém item perecível, o percentual de desconto aplicado e o total.
        """)]
    public string ConsultarPedido(
        [Description("Id do pedido (1 a 5)")] int id)
    {
        var pedido = _repositorio.PorId(id);

        if (pedido is null)
            return $"Pedido {id} não encontrado.";

        return JsonSerializer.Serialize(new
        {
            pedido.Id,
            Cliente = pedido.Cliente.Nome,
            Tier = pedido.Cliente.Tier.ToString(),
            pedido.Subtotal,
            pedido.QuantidadeDeItens,
            pedido.ContemPerecivel,
            pedido.PrimeiraCompraDoMes,
            PercentualDesconto = pedido.PercentualDesconto,
            pedido.ValorDesconto,
            pedido.Total
        });
    }
}
