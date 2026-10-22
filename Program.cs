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
using (StreamReader leitor = new StreamReader(@"C:\Users\marco\source\repos\forca\program.cs"))
{
    string linha;

    while ((linha = leitor.ReadLine()) != null)
    {
        // aqui vou colocar os métodos de leitura e filtro
        // se não for nulo, método recebe linha
        Console.WriteLine(linha);
    }
}

// 1. Colocar uma condição if (linha.Contains("()")).
// 2.Dentro desse if, colocar a ação que deseja executar quando os caracteres forem encontrados.

class Filtros
{
    /*
     • Contains("()"): Use se apenas quer saber se a linha atual que foi lida contém esses caracteres. Ele retorna verdadeiro (true) ou falso (false).
• IndexOf("()"): Use se além de saber se existe, também precisa saber a posição exata (o índice) onde esses caracteres começam na linha. Se não encontrar, ele retorna -1.
     */

    void IdentificaClasse(string linha)
    {
        // StrimgComparison ignora a diferença entre maiúsculas e minúsculas
        if (linha.Contains("class", StringComparison.OrdinalIgnoreCase))
        {
            // aí preciso identificar a palavra que vem depois e imprimi-la
            // Posso penar num molde de apresentação do tipo "Classe:, variáveis etc" 
        }
    }

    void IdentificaMetodo(string linha)
    {
        if (linha.Contains("class"))
        {
            // aí preciso identificar a palavra que vem depois (até a segunda aspa) e imprimi-la
        }
    }

    // só está a estrutura, não está pronto
    int ContaLinhas(string linha)
    {
        int quantasLinhas = 0;

        while ((linha = leitor.ReadLine()) != null)
        {
            quantasLinhas++;
        }
        return quantasLinhas;
    }

}
