using MVPStore.Dominio;

namespace MVPStore.Dominio.Tests;

/// <summary>
/// Os três casos que sustentam a palestra. Se algum quebrar,
/// o número do slide 8 está errado — conserte o slide, não o teste.
/// </summary>
public class CalculadoraDescontoTests
{
    [Fact(DisplayName = "CASO A ⭐ item perecível trava o desconto em 4%, mesmo com 14,6% acumulados")]
    public void CasoA_ComPerecivel_TravaEmQuatroPorCento()
    {
        var desconto = CalculadoraDesconto.Calcular(
            subtotal: 850m,
            tier: Tier.Ouro,
            primeiraCompraDoMes: true,
            quantidadeDeItens: 3,
            contemPerecivel: true);

        Assert.Equal(4.0m, desconto);
    }

    [Fact(DisplayName = "CASO B — mesmo pedido sem perecível vai a 12% pelo teto global")]
    public void CasoB_SemPerecivel_LimitadoPeloTetoGlobal()
    {
        var desconto = CalculadoraDesconto.Calcular(
            subtotal: 850m,
            tier: Tier.Ouro,
            primeiraCompraDoMes: true,
            quantidadeDeItens: 3,
            contemPerecivel: false);

        Assert.Equal(12.0m, desconto);
    }

    [Fact(DisplayName = "CASO C — 5,6% arredonda PARA BAIXO em múltiplo de 0,5% => 5,5%")]
    public void CasoC_ArredondaParaBaixoEmMeioPontoPercentual()
    {
        var desconto = CalculadoraDesconto.Calcular(
            subtotal: 520m,
            tier: Tier.Bronze,
            primeiraCompraDoMes: false,
            quantidadeDeItens: 3,
            contemPerecivel: false);

        Assert.Equal(5.5m, desconto);
    }

    [Theory(DisplayName = "Bônus por item conta no máximo 5 itens")]
    [InlineData(5, 6.0)]
    [InlineData(9, 6.0)]
    public void BonusPorItem_LimitadoACincoItens(int itens, decimal esperado)
    {
        var desconto = CalculadoraDesconto.Calcular(
            subtotal: 500m,
            tier: Tier.Bronze,
            primeiraCompraDoMes: false,
            quantidadeDeItens: itens,
            contemPerecivel: false);

        Assert.Equal(esperado, desconto);
    }

    [Fact(DisplayName = "Nenhuma combinação ultrapassa o teto global de 12%")]
    public void NuncaUltrapassaOTetoGlobal()
    {
        var desconto = CalculadoraDesconto.Calcular(
            subtotal: 999_999m,
            tier: Tier.Ouro,
            primeiraCompraDoMes: true,
            quantidadeDeItens: 500,
            contemPerecivel: false);

        Assert.Equal(CalculadoraDesconto.TetoGlobal, desconto);
    }

    [Fact(DisplayName = "Seed: pedido 3 e pedido 4 são quase idênticos — 4% contra 12%")]
    public void Seed_Pedidos3e4_SaoOParDePalco()
    {
        var repo = new RepositorioPedidos();

        var comPerecivel = repo.PorId(3)!;
        var semPerecivel = repo.PorId(4)!;

        Assert.Equal(850m, comPerecivel.Subtotal);
        Assert.Equal(850m, semPerecivel.Subtotal);
        Assert.Equal(Tier.Ouro, comPerecivel.Cliente.Tier);
        Assert.Equal(Tier.Ouro, semPerecivel.Cliente.Tier);

        Assert.Equal(4.0m, comPerecivel.PercentualDesconto);
        Assert.Equal(12.0m, semPerecivel.PercentualDesconto);
    }

    [Fact(DisplayName = "Formatação usa vírgula decimal pt-BR")]
    public void Formatacao_UsaPtBr()
    {
        Assert.Equal("5,5%", CalculadoraDesconto.FormatarParaExibicao(5.5m));
        Assert.Equal("4%", CalculadoraDesconto.FormatarParaExibicao(4.0m));
    }
}
