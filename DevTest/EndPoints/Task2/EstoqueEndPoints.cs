using DevTest.Dtos.Task2;

namespace DevTest.EndPoints.Task2;

public static class EstoqueEndPoints
{
    // Simulando o banco de dados em memória
    private static List<ProdutoDto> _estoque = new List<ProdutoDto>
    {
        new ProdutoDto { CodigoProduto = 101, DescricaoProduto = "Caneta Azul", Estoque = 150 },
        new ProdutoDto { CodigoProduto = 102, DescricaoProduto = "Caderno Universitário", Estoque = 75 },
        new ProdutoDto { CodigoProduto = 103, DescricaoProduto = "Borracha Branca", Estoque = 200 },
        new ProdutoDto { CodigoProduto = 104, DescricaoProduto = "Lápis Preto HB", Estoque = 320 },
        new ProdutoDto { CodigoProduto = 105, DescricaoProduto = "Marcador de Texto Amarelo", Estoque = 90 }
    };

    private static List<MovimentacaoDto> _movimentacoes = new List<MovimentacaoDto>();

    public static WebApplication MapEstoqueEndPoints(this WebApplication app)
    {
        app.MapGet("/estoque", () => { return Results.Ok(_estoque); });

        app.MapPost("/estoque/movimentacao", (MovimentacaoDto movimentacao) =>
        {
            var produto = _estoque.FirstOrDefault(p => p.CodigoProduto == movimentacao.CodigoProduto);

            if (produto == null)
                return Results.NotFound("Produto não encontrado.");

            produto.Estoque += movimentacao.Quantidade;

            return Results.Ok(new
            {
                movimentacao.Id,
                Produto = produto.DescricaoProduto,
                Movimentacao = movimentacao.DescricaoMovimentacao,
                QuantidadeMovimentada = movimentacao.Quantidade,
                EstoqueFinal = produto.Estoque
            });
        });
        
        return app;
    }
}