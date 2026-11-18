using Carto.Core;
using System.IO; // para usar caminhos de arquivos

// Começo da API

// Construtor da aplicação web
var builder = WebApplication.CreateBuilder(args);

// Suporte para testar a API no navegador (OpenAPI/Swagger)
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

// Filtro de segurança que redireciona pedidos sem criptografia (HTTP) para uma conexão critptografada (HTTPS)
app.UseHttpsRedirection();

// Endpoint que recebe o arquivo .cs
app.MapPost("/api/mapa", async (IFormFile arquivo) =>
{
    // 1. Verifica se algum arquivo foi enviado
    if (arquivo == null || arquivo.Length == 0)
        return Results.BadRequest("Por favor, envie um arquivo .cs válido.");

    // 2. Lê o conteúdo de texto do arquivo enviado na memória
    using var leitor = new StreamReader(arquivo.OpenReadStream());
    string codigoCSharp = await leitor.ReadToEndAsync();

    // 3. Chama a sua classe Filtros (ajuste o nome do método conforme o seu código)
    // Exemplo: var mapa = Filtros.GerarMapa(codigoCSharp);

    // 4. Devolve o resultado pronto em JSON (Status 200 OK)
    return Results.Ok(new
    {
        NomeArquivo = arquivo.FileName,
        TamanhoBytes = arquivo.Length,
        Mensagem = "Arquivo recebido com sucesso! Pronto para passar nos Filtros."
        // Resultado = mapa 
    });
})
.DisableAntiforgery(); // Necessário no .NET moderno para aceitar upload de arquivos facilmente

app.Run();

// Programa começa aqui
string codigo = File.ReadAllText(@"D:\using System.txt");

Filtros.AplicaFiltros(codigo);