using Papiro;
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

*/

/* Using garante que o objeto seja descartado ao terminar o bloco, mesmo se ocorrer uma exceção.
 Ele lê uma linha de cada vez, sem sobrecarregar a memória.
 Aqui instancio um objeto (leitor) da classe StreamReader. 
 O objeto le o arquivo para o qual aponta, a despeito do código entre as chaves
 As chaves dizem o que ele deve fazer com a informação que lê
 */

// É static porque filtros não vai armazenar dados.

    using (StreamReader leitor = new StreamReader(@"C:\Users\marco\source\repos\forca\program.cs"))
    {
        string linha;
        Filtros.ChamaMetodos(leitor);
    }