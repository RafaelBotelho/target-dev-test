using DevTest.EndPoints;
using DevTest.EndPoints.Task1;
using DevTest.EndPoints.Task2;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapVendasEndPoints();
app.MapEstoqueEndPoints();
app.MapJurosEndPoints();

app.Run();