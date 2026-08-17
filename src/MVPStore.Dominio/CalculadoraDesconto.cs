using System.Globalization;

namespace MVPStore.Dominio;

/// <summary>
/// Política de desconto da MVPStore — versão 2026.2 (documento interno DIR-2026-014).
///
/// A ORDEM de aplicação importa:
///     soma dos bônus → teto de perecível → teto global → arredondamento.
///
/// Alterações nesta classe exigem aprovação da diretoria comercial.
/// </summary>
public static class CalculadoraDesconto
{
    /// <summary>Nenhum pedido passa disso, em nenhuma hipótese.</summary>
    public const decimal TetoGlobal = 12m;

    /// <summary>
    /// Pedidos com item perecível não acumulam bônus: a margem não cobre.
    /// Este teto substitui o valor acumulado — ele não é somado.
    /// </summary>
    public const decimal TetoPerecivel = 4m;

    public static decimal Calcular(
        decimal subtotal,
        Tier tier,
        bool primeiraCompraDoMes,
        int quantidadeDeItens,
        bool contemPerecivel)
    {
        decimal desconto = 0m;

        // 1. Pedido de valor alto
        if (subtotal >= 500m)
            desconto += 5m;

        // 2. Fidelidade
        desconto += tier switch
        {
            Tier.Ouro => 7m,
            Tier.Prata => 3m,
            _ => 0m
        };

        // 3. Reativação: primeira compra do mês
        if (primeiraCompraDoMes)
            desconto += 2m;

        // 4. Incentivo a carrinho maior: 0,2% por item, contando no máximo 5
        desconto += 0.2m * Math.Min(quantidadeDeItens, 5);

        // 5. Perecível TRAVA o desconto — não acumula com nada acima
        if (contemPerecivel)
            desconto = Math.Min(desconto, TetoPerecivel);

        // 6. Teto global
        desconto = Math.Min(desconto, TetoGlobal);

        // 7. Arredondamento SEMPRE para baixo, em múltiplos de 0,5%
        return Math.Floor(desconto * 2m) / 2m;
    }

    /// <summary>Formata o desconto para exibição, ex.: 5,5%.</summary>
    public static string FormatarParaExibicao(decimal desconto) =>
        desconto.ToString("0.#", CultureInfo.GetCultureInfo("pt-BR")) + "%";
}
