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


/* 
Aqui é o Endpoint: recebe o arquivo .cs (uma requisição HTTP do tipo POST)
app é o objeto que representa a aplicação web;
.MapPost()método que registra uma rota que aceita requisições HTTP do tipo POST.

IFormFile: um tipo do ASP.NET Core que representa um arquivo enviado por uma requisição.
=> operador lambda (uma função resumida) que faz o seguiinte: quando alguém fizer um POST para /api/mapa, execute a função a seguir, recebendo um arquivo chamado arquivo.

Ele indica o início do corpo de uma função escrita de forma simplificada.
*/
app.MapPost("/api/mapa", async (IFormFile arquivo) =>
{
    if (arquivo == null || arquivo.Length == 0)
        return Results.BadRequest("Arquivo vazio. Envie um arquivo válido.");

    // Pega a extensão do arquivo
    string extensao = Path.GetExtension(arquivo.FileName);

    // Compara ignorando maiúsculas e minúsculas (aceita tanto .cs quanto .CS)
    if (!string.Equals(extensao, ".cs", StringComparison.OrdinalIgnoreCase))
        return Results.BadRequest("Formato inválido. Por favor, envie apenas arquivos .cs.");

    using var leitor = new StreamReader(arquivo.OpenReadStream());
    string codigoCSharp = await leitor.ReadToEndAsync();

    // Maestro: a extração devolve os dados; o gerador transforma os dados em Mermaid.
    var modelo = FiltrosRoslyn.Extrair(codigoCSharp);
    var mapa = GeradorMermaid.Gerar(modelo);

    // Retorna em JSON (200 OK)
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
