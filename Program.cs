using System.IO; // Para conseguir usar o caminho de arquivos


/*
1. Ler o arquivo. Você já pode fazer isso com File.ReadAllLines() ou StreamReader.
2. Identificar os métodos. Inicialmente, você pode procurar declarações como void Atacar() e reconhecer onde o método começa e termina pelas chaves {}.
3. Identificar as variáveis. Dentro de cada método, procurar declarações como int dano = 10; e guardar seus nomes e tipos.
O principal desafio será saber quais variáveis pertencem à classe e quais pertencem a cada método. Para isso, você pode acompanhar a abertura e o fechamento das chaves, mantendo o controle de em qual bloco do código está.
Há uma ressalva: procurar texto e contar chaves funciona para um primeiro exercício, mas pode falhar com comentários, strings e algumas construções mais complexas de C#. Quando chegar a esse ponto, o Roslyn pode resolver essas dificuldades sem que você precise reinventar um analisador de código.
 */

/* função que recebe o endereço do arquivo a ser lido. Vou implementá-la depois.

// Preciso desenvolver uma função que recebe o endereço do teclado e valida.
string caminho = @"C:\Projetos\Finita\Personagem.cs";

*/

// substituir pelo usuário escrever o caminho, depois. é a instância da classe leitora
/*1.Tipo
StreamReader
É a classe do objeto que você quer criar.


2. Variável
leitor
É a variável que guardará a referência ao objeto criado.


3. Construtor e argumento
new StreamReader(@"C:\restante do endereço")
O new cria o objeto, e o texto entre parênteses é passado ao construtor como argumento.
StreamReader leitor = new StreamReader(@"C:restante do endereço");

// função que lê linhas
*/

// Using garante que o objeto seja descartado ao terminar o bloco, mesmo se ocorrer uma exceção.
using (StreamReader leitor = new StreamReader(@"C:\Users\marco\source\repos\forca\program.cs")
{
    string linha;

    while ((linha = leitor.ReadLine()) != null)
    {
        Console.WriteLine(linha);
    }
}


// Em C#, a barra invertida é usada para caracteres especiais em strings, por isso, acrescento @
string[] linhas = File.ReadAllLines(@"C:\Users\marco\source\repos\forca\program.cs");

foreach (string linha in linhas)
{
    Console.WriteLine(linha);
}

