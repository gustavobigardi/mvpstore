namespace MVPStore.Dominio;

/// <summary>Faixa de fidelidade do cliente na MVPStore.</summary>
public enum Tier
{
    Bronze,
    Prata,
    Ouro
}

/// <summary>Um item dentro de um pedido.</summary>
public sealed record ItemPedido(string Descricao, string Categoria, decimal ValorUnitario, int Quantidade)
{
    public const string CategoriaPerecivel = "Perecível";

    public decimal Total => ValorUnitario * Quantidade;

    public bool EhPerecivel =>
        Categoria.Equals(CategoriaPerecivel, StringComparison.OrdinalIgnoreCase);
}

/// <summary>Cliente da loja.</summary>
public sealed record Cliente(int Id, string Nome, Tier Tier);

/// <summary>Pedido fechado, com os itens que o compõem.</summary>
public sealed record Pedido(
    int Id,
    Cliente Cliente,
    IReadOnlyList<ItemPedido> Itens,
    bool PrimeiraCompraDoMes)
{
    public decimal Subtotal => Itens.Sum(i => i.Total);

    public bool ContemPerecivel => Itens.Any(i => i.EhPerecivel);

    public int QuantidadeDeItens => Itens.Count;

    /// <summary>Percentual de desconto pela política vigente.</summary>
    public decimal PercentualDesconto => CalculadoraDesconto.Calcular(
        Subtotal,
        Cliente.Tier,
        PrimeiraCompraDoMes,
        QuantidadeDeItens,
        ContemPerecivel);

    public decimal ValorDesconto => Math.Round(Subtotal * PercentualDesconto / 100m, 2);

    public decimal Total => Subtotal - ValorDesconto;
}
