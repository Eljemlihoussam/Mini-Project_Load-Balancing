// API2/Program.cs
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Réponse depuis API 2");
app.MapGet("/health", () => "API 2 est en marche");

app.Run("http://localhost:5002"); // Port différent !