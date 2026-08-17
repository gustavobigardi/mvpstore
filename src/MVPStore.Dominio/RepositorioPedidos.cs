namespace MVPStore.Dominio;

/// <summary>
/// Repositório in-memory com dados de demonstração.
/// Sem banco de propósito: a palestra tem 40 minutos.
/// </summary>
public sealed class RepositorioPedidos
{
    private static readonly Cliente AnaPaula = new(1, "Ana Paula Ribeiro", Tier.Prata);
    private static readonly Cliente Bruno = new(2, "Bruno Tanaka", Tier.Bronze);
    private static readonly Cliente Carla = new(3, "Carla Menezes", Tier.Ouro);
    private static readonly Cliente Diego = new(4, "Diego Almeida", Tier.Ouro);
    private static readonly Cliente Eduarda = new(5, "Eduarda Nogueira", Tier.Bronze);

    private static readonly IReadOnlyList<Pedido> Pedidos =
    [
        // 3,4% bruto → 3% (nenhum teto; só o arredondamento pra baixo)
        new Pedido(1, AnaPaula,
        [
            new ItemPedido("Caneca de cerâmica 300ml", "Utensílios", 60.00m, 2),
            new ItemPedido("Prensa francesa 350ml", "Equipamentos", 200.00m, 1)
        ],
        PrimeiraCompraDoMes: false),

        // 7,8% bruto → 7,5%
        new Pedido(2, Bruno,
        [
            new ItemPedido("Xícara de espresso (par)", "Utensílios", 70.00m, 2),
            new ItemPedido("Bandeja de servir inox", "Utensílios", 120.00m, 1),
            new ItemPedido("Porta-filtro 58mm", "Equipamentos", 180.00m, 1),
            new ItemPedido("Kit de limpeza para máquina", "Manutenção", 200.00m, 1)
        ],
        PrimeiraCompraDoMes: true),

        // ⭐ CASO A — 14,6% bruto → travado em 4% pelo perecível.
        // É o pedido que a palestra inteira usa. Não altere.
        new Pedido(3, Carla,
        [
            new ItemPedido("Café em grãos especial 1kg", ItemPedido.CategoriaPerecivel, 89.90m, 1),
            new ItemPedido("Cafeteira italiana 6 xícaras", "Utensílios", 180.05m, 2),
            new ItemPedido("Moedor de café elétrico", "Equipamentos", 400.00m, 1)
        ],
        PrimeiraCompraDoMes: true),

        // ⭐ CASO B — mesmo subtotal, mesmo tier, mesma condição do pedido 3,
        // só que SEM perecível: 14,6% bruto → 12% pelo teto global.
        // Fica ao lado do 3 na tela de propósito: 4% vs 12%.
        new Pedido(4, Diego,
        [
            new ItemPedido("Cafeteira italiana 6 xícaras", "Utensílios", 180.05m, 2),
            new ItemPedido("Moedor de café elétrico", "Equipamentos", 400.00m, 1),
            new ItemPedido("Caneca térmica 500ml", "Utensílios", 89.90m, 1)
        ],
        PrimeiraCompraDoMes: true),

        // ⭐ CASO C — 5,6% bruto → 5,5%. A carta na manga do arredondamento.
        new Pedido(5, Eduarda,
        [
            new ItemPedido("Filtro de papel 103 (100un)", "Consumíveis", 22.50m, 2),
            new ItemPedido("Bule de vidro 1L", "Utensílios", 175.00m, 1),
            new ItemPedido("Balança de precisão 0,1g", "Equipamentos", 300.00m, 1)
        ],
        PrimeiraCompraDoMes: false)
    ];

    public IReadOnlyList<Pedido> Todos() => Pedidos;

    public Pedido? PorId(int id) => Pedidos.FirstOrDefault(p => p.Id == id);
}
