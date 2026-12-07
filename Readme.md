
🗺️ Carto

O Carto é uma ferramenta desenvolvida em C# para análise estática e mapeamento visual de código-fonte. Ele lê arquivos .cs, extrai sua estrutura sintática (classes, métodos, propriedades) e gera diagramas conceituais utilizando a sintaxe Mermaid.


🏗️ Arquitetura da Solução:

O projeto foi estruturado separando as responsabilidades em três camadas principais:
• Carto.Core: Biblioteca de classes (Class Library) que contém o núcleo da aplicação. Responsável pela leitura, filtragem sintática, validações de arquivo/caminho e geração do código Mermaid.
• Carto.API: Web API desenvolvida em ASP.NET Core (Minimal API) que expõe endpoints para envio de arquivos .cs e retorno do mapa conceitual gerado.
• Carto.CMD: Aplicação Console utilizada para execução local, testes rápidos e leitura direta via terminal.


🚀 Funcionalidades:

• ✅ Validação de Entrada: Verificação de caminhos (absolutos/relativos, caracteres inválidos) e validação de extensão (.cs).
• 🔍 Leitura e Análise de Código: Extração de elementos estruturais de arquivos C#.
• 📊 Geração de Diagramas: Conversão da estrutura analisada para diagramas visuais compatíveis com Mermaid.js.
• 🌐 Interface Web & CLI: Disponível tanto via requisições HTTP (API) quanto via linha de comando (CMD).


🛠️ Tecnologias Utilizadas:

• C# / .NET
• ASP.NET Core Web API
• Mermaid (Geração de diagramas)


⚙️ Como Executar:

Pré-requisitos:
• .NET SDK instalado na máquina.

Executando via Terminal (Console):

bash
dotnet run --project Carto.CMD


Executando a Web API:

bash
dotnet run --project Carto.API
Use o código com cuidado.
Após iniciar, acesse a documentação interativa (Swagger/OpenAPI) ou envie uma requisição POST para o endpoint /api/mapa anexando um arquivo .cs.


📌 Status do Projeto

🚧 Em desenvolvimento ativo.