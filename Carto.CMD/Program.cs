using Carto.Core;
using System.IO;
using System.Runtime.CompilerServices; // para usar caminhos de arquivos

Console.WriteLine("Bem vindo ao Carto - Versão CMD\n");

bool extensaoValida = false;
string endereco;

while (extensaoValida == false)
{ 
    Console.WriteLine("Digite o endereço do arquivo a ser analisado\nNota: esse caminho precisa ser absoluto (ex: C:\\pasta\\arquivo.cs) e não relativo (ex: .\\arquivo.cs).");

    endereco = Console.ReadLine();

    extensaoValida = ValidaExtensao.EhArquivoCSharp(endereco);
}



// À esquerda: dhamo a classe (ValidaEn...) para criar uma variável enum do tipo Statusvalidação (resultado). À direita: chamo o método para gerar o valor da variável.
ValidaEnderecoLocal.StatusValidacao resultado = ValidaEnderecoLocal.ValidarEndereco(endereco);

/* if (enderecoValido == false) Console.WriteLine("Endereço vazio. Envie um endereço válido.");
algo assim, ou um while
  

    ordem:
    ChamaValidadores()
    EnderecoEstaVazio()

    */

   