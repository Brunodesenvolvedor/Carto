using Carto.Core;
using System.IO; // para usar caminhos de arquivos

// Construtor da aplicação web
var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Ferramentas de preparação
var app = builder.Build();

// Ativa a tela de testes no navegador durante o desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Filtro de segurança. Redireciona pedidos sem criptografia (HTTP) para uma conexão critptografada (HTTPS)
app.UseHttpsRedirection();

// Endpoint: recebe o arquivo .cs
app.MapPost("/api/mapa", async (IFormFile arquivo) =>
{
    if (arquivo == null || arquivo.Length == 0)
        return Results.BadRequest("Por favor, envie um arquivo .cs válido.");

    using var leitor = new StreamReader(arquivo.OpenReadStream());
    string codigoCSharp = await leitor.ReadToEndAsync();

    var mapa = Filtros.AplicaFiltros(codigoCSharp);

    // Devolve o resultado pronto em JSON (Status 200 OK)
    return Results.Ok(new
    {
        NomeArquivo = arquivo.FileName,
        TamanhoBytes = arquivo.Length,
        Mensagem = "Arquivo recebido com sucesso!",
        Resultado = mapa
    });
})
.DisableAntiforgery(); // Necessário para aceitar upload de arquivos

app.Run();
