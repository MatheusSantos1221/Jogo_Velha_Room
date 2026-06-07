using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

Dictionary<string, Sala> salas = new Dictionary<string, Sala>();


app.MapPost("/criarSala", () =>
{  
    string salaID = Guid.NewGuid().ToString()[..4].ToUpper();

    while (salas.ContainsKey(salaID))
    {
        salaID = Guid.NewGuid().ToString()[..4].ToUpper();
    }

    salas[salaID] = new Sala();

    return Results.Ok(new { salaID = salaID });
});

app.MapPost("/entrarSala", (SalaRequest req) =>
{   
    string salaID = req.salaID;
    string simbolo = "";

    if(!salas.ContainsKey(salaID))
    {
        return Results.NotFound();
    }

    string playerID = Guid.NewGuid().ToString();
    Sala salaAtual = salas[salaID];

    if(salaAtual.pessoas >= 2)
    {
        return Results.NotFound("Sala cheia");
    }

    if(salaAtual.jogadorX == "")
    {
        salaAtual.jogadorX = playerID;
        simbolo = salaAtual.simboloX;
        salaAtual.pessoas++;
    }
    else if(salaAtual.jogadorO == "")
    {
        salaAtual.jogadorO = playerID;
        simbolo = salaAtual.simboloO;
        salaAtual.pessoas++;
    }

    return Results.Ok(new { 
        salaID = salaID,
        simbolo = simbolo
    });

});


app.MapGet("/atualizarSalaList", () =>
{
    return salas.Keys.ToList();
});

app.MapPost("/jogada", (SalaRequest jogada) =>
{
    Sala salaAtual = salas[jogada.salaID];

    if(salaAtual.tabuleiro[jogada.posicao] == null)
    {
        salaAtual.tabuleiro[jogada.posicao] = jogada.simbolo;
        if(salaAtual.vez == "X")
        {
            salaAtual.vez = "O";
        }
        else if(salaAtual.vez == "O")
        {
            salaAtual.vez = "X";
        }
    }

    return Results.Ok();
    
});

app.MapPost("/atualizarSalaJogo", (SalaRequest attJogo) =>
{
    Sala salaAtual = salas[attJogo.salaID];

    return new
    {
        tabuleiro = salaAtual.tabuleiro,
        vez = salaAtual.vez
    };
    
});

app.UseDefaultFiles();
app.UseStaticFiles();
app.Run();


class Sala()
{
    public string[] tabuleiro = new string[9];
    public string vez = "X";
    public string jogadorX = "";
    public string jogadorO = "";
    public string simboloX = "X";
    public string simboloO = "O";

    public int pessoas = 0;
}

public class SalaRequest()
{
    public string salaID { get; set; }
    public int posicao {get; set;}
    public string simbolo {get; set;}
}