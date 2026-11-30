using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDataContext>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AcessoTotal", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.MapGet("/", () => "COLOQUE O SEU NOME");

//ENDPOINTS DE CHAMADO
//GET: http://localhost:5000/api/chamado/listar
app.MapGet("/api/chamado/listar", ([FromServices] AppDataContext ctx) =>
{
    if (ctx.Chamados.Any())
    {
        return Results.Ok(ctx.Chamados.ToList());
    }
    return Results.NotFound("Nenhum chamado encontrado");
});

//POST: http://localhost:5000/api/chamado/cadastrar
app.MapPost("/api/chamado/cadastrar", ([FromServices] AppDataContext ctx, [FromBody] Chamado chamado) =>
{
    ctx.Chamados.Add(chamado);
    ctx.SaveChanges();
    return Results.Created("", chamado);
});

//PATCH: http://localhost:5000/api/chamado/alterar/{id}
app.MapPatch("/api/chamado/alterar/{id}", ([FromServices] AppDataContext ctx, [FromRoute] int id) =>
{


    Chamado? chamadoEncontrado = ctx.Chamados.Find(id);
    if (chamadoEncontrado is null)
    {
        return Results.NotFound("Chamado não encontrado!");
    }

    if (chamadoEncontrado.Status == "Aberto")
    {
    chamadoEncontrado.Status = "Em atendimento";
    }
    else if (chamadoEncontrado.Status == "Em atendimento")
    {
    chamadoEncontrado.Status = "Resolvido";
    }

    ctx.Chamados.Update(chamadoEncontrado);
    ctx.SaveChanges();

    return Results.Ok(chamadoEncontrado);
    //Implementar a alteração do status do chamado


});

//GET: http://localhost:5000/api/chamado/naoresolvidos
app.MapGet("/api/chamado/naoresolvidos", ([FromServices] AppDataContext ctx) =>
{
    

    var chamados = ctx.Chamados
        .Where(chamados => chamados.Status == "Aberto" || chamados.Status == "Em atendimento")
        .ToList();

    return Results.Ok(chamados);
    //Implementar a listagem dos chamados não resolvidos

});

//GET: http://localhost:5000/api/chamado/resolvidos
app.MapGet("/api/chamado/resolvidos", ([FromServices] AppDataContext ctx) =>
{
    //Implementar a listagem dos chamados resolvidos
var chamados = ctx.Chamados
        .Where(chamados => chamados.Status == "Fechado" )
        .ToList();

    return Results.Ok(chamados);

});

app.UseCors("AcessoTotal");

app.Run();
