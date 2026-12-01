namespace Pizzaria.Data
{
    /// <summary>Carga inicial do cardápio. Os caminhos de imagem estão listados em IMAGENS_NECESSARIAS.txt.</summary>
    public static class DadosIniciais
    {
        private const string Tradicionais = "Pizzas Tradicionais";
        private const string Especiais = "Pizzas Especiais";
        private const string Doces = "Pizzas Doces";
        private const string Bebidas = "Bebidas";

        public static readonly (string Nome, string Descricao)[] Categorias =
        {
            (Tradicionais, "Os sabores clássicos da casa."),
            (Especiais, "Receitas com ingredientes selecionados."),
            (Doces, "Para fechar o pedido com sobremesa."),
            (Bebidas, "Refrigerantes e sucos gelados.")
        };

        public static readonly (string Categoria, string Nome, string Descricao, decimal Preco,
            string Tamanho, string Imagem, bool Destaque)[] Produtos =
        {
            (Tradicionais, "Calabresa", "Molho de tomate, mussarela, calabresa fatiada, cebola e orégano.",
                49.90m, "Grande", "/images/pizzas/calabresa.jpg", true),
            (Tradicionais, "Mussarela", "Molho de tomate, mussarela, rodelas de tomate, azeitonas e orégano.",
                44.90m, "Grande", "/images/pizzas/mussarela.jpg", false),
            (Tradicionais, "Portuguesa", "Molho de tomate, mussarela, presunto, ovos, cebola, ervilha e azeitonas.",
                54.90m, "Grande", "/images/pizzas/portuguesa.jpg", true),
            (Tradicionais, "Frango com Catupiry", "Molho de tomate, frango desfiado temperado, catupiry e orégano.",
                55.90m, "Grande", "/images/pizzas/frango-catupiry.jpg", false),
            (Especiais, "Quatro Queijos", "Molho de tomate, mussarela, provolone, parmesão e gorgonzola.",
                62.90m, "Grande", "/images/pizzas/quatro-queijos.jpg", true),
            (Especiais, "Pepperoni", "Molho de tomate, mussarela em dobro, pepperoni e orégano.",
                64.90m, "Grande", "/images/pizzas/pepperoni.jpg", false),
            (Doces, "Chocolate com Morango", "Chocolate ao leite derretido coberto com morangos frescos.",
                46.90m, "Média", "/images/pizzas/chocolate-morango.jpg", true),
            (Doces, "Romeu e Julieta", "Mussarela com goiabada cremosa.",
                42.90m, "Média", "/images/pizzas/romeu-julieta.jpg", false),
            (Bebidas, "Coca-Cola", "Refrigerante de cola, garrafa de 2 litros.",
                14.00m, "2 L", "/images/bebidas/coca-cola.jpg", false),
            (Bebidas, "Guaraná Antarctica", "Refrigerante de guaraná, garrafa de 2 litros.",
                12.00m, "2 L", "/images/bebidas/guarana-antarctica.jpg", false)
        };
    }
}
