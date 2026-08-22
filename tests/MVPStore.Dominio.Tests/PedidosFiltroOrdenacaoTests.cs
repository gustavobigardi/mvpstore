using MVPStore.Dominio;

namespace MVPStore.Dominio.Tests;

/// <summary>
/// Testa a lógica de filtro por cliente e ordenação por subtotal
/// usada na página /pedidos.
/// </summary>
public class PedidosFiltroOrdenacaoTests
{
    private static readonly Cliente AnaPaula = new(1, "Ana Paula Ribeiro", Tier.Prata);
    private static readonly Cliente Carla     = new(3, "Carla Menezes",    Tier.Ouro);
    private static readonly Cliente Diego     = new(4, "Diego Almeida",    Tier.Ouro);

    private static readonly IReadOnlyList<Pedido> Pedidos =
    [
        new Pedido(1, AnaPaula,
        [
            new ItemPedido("Caneca", "Utensílios", 60.00m, 2)  // Subtotal 120
        ], PrimeiraCompraDoMes: false),

        new Pedido(3, Carla,
        [
            new ItemPedido("Café", ItemPedido.CategoriaPerecivel, 89.90m, 1), // Subtotal 89.90
            new ItemPedido("Cafeteira", "Utensílios", 180.05m, 2)
        ], PrimeiraCompraDoMes: true),

        new Pedido(4, Diego,
        [
            new ItemPedido("Cafeteira", "Utensílios", 180.05m, 2),
            new ItemPedido("Moedor",   "Equipamentos", 400.00m, 1) // Subtotal 760.10
        ], PrimeiraCompraDoMes: true),
    ];

    // --------------- filtro ---------------

    [Fact(DisplayName = "Filtro vazio retorna todos os pedidos")]
    public void FiltroVazio_RetornaTodos()
    {
        var resultado = FiltrarPorCliente(Pedidos, "");
        Assert.Equal(3, resultado.Count());
    }

    [Fact(DisplayName = "Filtro por 'carla' (minúsculo) encontra Carla Menezes")]
    public void FiltroParcialCaseInsensitive_EncontraCarla()
    {
        var resultado = FiltrarPorCliente(Pedidos, "carla").ToList();
        Assert.Single(resultado);
        Assert.Equal("Carla Menezes", resultado[0].Cliente.Nome);
    }

    [Fact(DisplayName = "Filtro parcial 'ana' encontra Ana Paula Ribeiro")]
    public void FiltroParcial_EncontraAnaPaula()
    {
        var resultado = FiltrarPorCliente(Pedidos, "ana").ToList();
        Assert.Single(resultado);
        Assert.Equal("Ana Paula Ribeiro", resultado[0].Cliente.Nome);
    }

    [Fact(DisplayName = "Filtro sem correspondência retorna lista vazia")]
    public void FiltroSemCorrespondencia_RetornaVazio()
    {
        var resultado = FiltrarPorCliente(Pedidos, "xyz");
        Assert.Empty(resultado);
    }

    // --------------- ordenação ---------------

    [Fact(DisplayName = "Ordenação crescente: menor subtotal primeiro")]
    public void OrdenacaoCrescente_MenorSubtotalPrimeiro()
    {
        var resultado = OrdenarPorSubtotal(Pedidos, crescente: true).ToList();
        Assert.True(resultado[0].Subtotal <= resultado[1].Subtotal);
        Assert.True(resultado[1].Subtotal <= resultado[2].Subtotal);
    }

    [Fact(DisplayName = "Ordenação decrescente: maior subtotal primeiro")]
    public void OrdenacaoDecrescente_MaiorSubtotalPrimeiro()
    {
        var resultado = OrdenarPorSubtotal(Pedidos, crescente: false).ToList();
        Assert.True(resultado[0].Subtotal >= resultado[1].Subtotal);
        Assert.True(resultado[1].Subtotal >= resultado[2].Subtotal);
    }

    // --------------- helpers (espelham a lógica do componente Razor) ---------------

    private static IEnumerable<Pedido> FiltrarPorCliente(IEnumerable<Pedido> pedidos, string busca)
    {
        if (string.IsNullOrWhiteSpace(busca))
            return pedidos;

        return pedidos.Where(p =>
            p.Cliente.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase));
    }

    private static IEnumerable<Pedido> OrdenarPorSubtotal(IEnumerable<Pedido> pedidos, bool crescente) =>
        crescente
            ? pedidos.OrderBy(p => p.Subtotal)
            : pedidos.OrderByDescending(p => p.Subtotal);
}
