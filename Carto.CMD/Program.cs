using Carto.Core;
using Carto.Core.Modelo;
using System.IO;
using System.Runtime.CompilerServices; // para usar caminhos de arquivos

// parei aqui, fiz a validação do endereço e da extensão. Agora preciso chamar as funções do programa

Console.WriteLine("Bem vindo ao Carto - Versão CMD\n");

bool caminhoValido = false;

string endereco = string.Empty;

// Valida primeiro o caminho, depois o arquivo

while(!caminhoValido)
{
    Console.WriteLine("Digite o endereço do arquivo a ser analisado\nNota: esse caminho precisa ser absoluto (ex: C:\\pasta\\arquivo.cs) e não relativo (ex: .\\arquivo.cs).");

    endereco = Console.ReadLine() ?? string.Empty;

    // À esquerda: chamo a classe (ValidaEn...) para criar uma variável enum do tipo Statusvalidação (resultado). À direita: chamo o método para gerar o valor da variável.
    ValidaEnderecoLocal.StatusValidacao resultado = ValidaEnderecoLocal.ValidarEndereco(endereco);

    // Pega o enum e dá uma mensagem equivalente ao erro
    switch (resultado)
    {
        case ValidaEnderecoLocal.StatusValidacao.EnderecoVazio:
            Console.WriteLine("Erro: O endereço não pode ficar em branco. Tente novamente.\n");
            break;

        case ValidaEnderecoLocal.StatusValidacao.EnderecoNaoAbsoluto:
            Console.WriteLine("Erro: O caminho informado não é absoluto (ex: C:\\pasta\\arquivo.cs).\n");
            break;

        // Caso seja válido, segue-se o if
        case ValidaEnderecoLocal.StatusValidacao.Valido:

            if (ValidaExtensao.EhArquivoCSharp(endereco))
            {
                caminhoValido = true;
            }
            else
            {
                Console.WriteLine("Erro: O arquivo precisa ter a extensão .cs. Tente novamente.\n");
            }
            break;
    }
}


// tenho que passar o arquivo c#

// Abre o arquivo e lê todo o código C# como uma string
string codigoFonte = File.ReadAllText(endereco);

// Passa o texto do código para Filtros
List<ClasseInfo> classesEncontradas = Filtros.Extrair(codigoFonte);


// List<ClasseInfo> classesEncontradas = Filtros.Extrair(endereco);

// mermaid em seguida