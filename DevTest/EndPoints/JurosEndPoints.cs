using DevTest.Dtos.Task3;

namespace DevTest.EndPoints;

public static class JurosEndPoints
{
    private const decimal MultaPorDia = 0.025m;
    
    public static WebApplication MapJurosEndPoints(this WebApplication app)
    {
        app.MapPost("/calcular-juros", (JurosDto dados) =>
        {
            Dictionary<string, double> resultados = new();

            foreach (var item in dados.pagamentos)
            {
                double valorOriginal = item.ValorOriginal;
                DateTime dataVencimento = item.DataVencimento;
                double juros = 0;
                
                int diasDeAtraso = (DateTime.Today - dataVencimento).Days;
                    
                if (diasDeAtraso > 0)
                    juros = valorOriginal * 0.025 * diasDeAtraso;
                
                double valorTotal = valorOriginal + juros;
                
                resultados[item.id] = valorTotal;
            }

            return Results.Ok(resultados);
        });

        return app;
    }
    
    public static decimal CalcularJuros(decimal valorOriginal, DateTime dataVencimento)
    {
        if (dataVencimento >= DateTime.Today)
            return 0;
        
        int diasDeAtraso = (DateTime.Today - dataVencimento).Days;
        decimal juros = valorOriginal * MultaPorDia * diasDeAtraso;

        return juros;
    }

    public static decimal CalcularValorTotal(decimal valorOriginal, decimal juros)
    {
        return valorOriginal + juros;
    }
}