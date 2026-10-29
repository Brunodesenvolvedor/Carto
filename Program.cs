

/* função que recebe o endereço do arquivo a ser lido. Vou implementá-la depois.

// Preciso desenvolver uma função que recebe o endereço do teclado e valida.
string caminho = @"C:\Projetos\Finita\Personagem.cs";

*/

/* Using garante que o objeto seja descartado ao terminar o bloco, mesmo se ocorrer uma exceção.
 Ele lê uma linha de cada vez, sem sobrecarregar a memória.
 Aqui instancio um objeto (leitor) da classe StreamReader. 
 O objeto le o arquivo para o qual aponta, a despeito do código entre as chaves
 As chaves dizem o que ele deve fazer com a informação que lê
 */


using Papiro;
using System.IO; // para usar caminhos de arquivos

string codigo = File.ReadAllText(@"C:\Users\marco\source\repos\forca\program.cs");

Filtros.AplicaFiltros(codigo);