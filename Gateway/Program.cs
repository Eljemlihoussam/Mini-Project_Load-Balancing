using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Liste des serveurs backend
var servers = new[]
{
    "http://localhost:5001",
    "http://localhost:5002"
};

var currentServerIndex = 0;
var httpClient = new HttpClient();

// Middleware pour redistribuer les requêtes
app.MapFallback(async (HttpContext context) =>
{
    try
    {
        // Sélection du serveur (round-robin simple)
        var selectedServer = servers[currentServerIndex % servers.Length];
        currentServerIndex++;

        // Construire l'URL complète
        var targetUrl = $"{selectedServer}{context.Request.Path}{context.Request.QueryString}";

        Console.WriteLine($"Redirection vers: {targetUrl}");

        // Faire la requête vers le backend
        var response = await httpClient.GetAsync(targetUrl);
        var content = await response.Content.ReadAsStringAsync();

        // Retourner la réponse au client
        return Results.Content($"[Gateway] {content}", "text/plain", null, (int)response.StatusCode);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erreur: {ex.Message}");
        return Results.Problem("Erreur du gateway");
    }
});

Console.WriteLine("Gateway démarré sur http://localhost:5000");
Console.WriteLine("Redirection vers:");
Console.WriteLine("- http://localhost:5001 (API1)");
Console.WriteLine("- http://localhost:5002 (API2)");

app.Run("http://localhost:5000");