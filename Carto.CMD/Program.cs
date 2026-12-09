using Carto.Core;
using System.IO;
using System.Runtime.CompilerServices; // para usar caminhos de arquivos

Console.WriteLine("Bem vindo ao Carto - Versão CMD\nDigite o endereço do arquivo por analisar");

string endereco = Console.ReadLine();

Console.WriteLine("Digite o endereço do arquivo a ser analisado\nNota: esse caminho precisa ser absoluto (ex: C:\\pasta\\arquivo.cs) e não relativo (ex: .\\arquivo.cs).");

// posso pedir todas as validações, se algum der false, gero uma mensagem e volto ao while, pedindo endereço

bool extensaoValida = ValidaExtensao.EhArquivoCSharp(endereco);

// À esquerda: dhamo a classe (ValidaEn...) para criar uma variável enum do tipo Statusvalidação (resultado). À direita: chamo o método para gerar o valor da variável.
ValidaEnderecoLocal.StatusValidacao resultado = ValidaEnderecoLocal.ValidarEndereco(endereco);

/* if (enderecoValido == false) Console.WriteLine("Endereço vazio. Envie um endereço válido.");
algo assim, ou um while
  

    ordem:
    ChamaValidadores()
    EnderecoEstaVazio()

    */

   