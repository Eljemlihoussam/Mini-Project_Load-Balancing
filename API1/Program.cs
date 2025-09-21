using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Réponse depuis API 1");
app.MapGet("/health", () => "API 1 est en marche");

app.Run("http://localhost:5001");