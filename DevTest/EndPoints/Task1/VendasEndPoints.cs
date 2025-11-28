using DevTest.Dtos.Task1;

namespace DevTest.EndPoints.Task1;

public static class VendasEndPoints
{
    public static WebApplication MapVendasEndPoints(this WebApplication app)
    {
        app.MapPost("/calcular-comissoes", (VendasDto dados) =>
        {
            Dictionary<string, double> comissoes = new();

            foreach (var venda in dados.vendas)
            {
                double valor = venda.valor;
                double comissao = 0;
                
                if (valor >= 500)
                    comissao = valor * 0.05;
                else if (valor >= 100)
                    comissao = valor * 0.01;

                if (!comissoes.ContainsKey(venda.vendedor))
                    comissoes[venda.vendedor] = 0;

                comissoes[venda.vendedor] += comissao;
            }

            return Results.Ok(comissoes);
        });
        
        return app;
    }
}