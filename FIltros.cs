using System;
using System.Collections.Generic;
using System.Text;

namespace Papiro
{
    static class Filtros
    {
        /*
        • Contains("()"): Use se apenas quer saber se a linha atual que foi lida contém esses caracteres. Ele retorna verdadeiro (true) ou falso (false).
        • IndexOf("()"): Use se além de saber se existe, também precisa saber a posição exata (o índice) onde esses caracteres começam na linha. Se não encontrar, ele retorna -1.
        */
        public static void ChamaMetodos(StreamReader objetoStream)
        {
            // aí esse método chama os métodos private 
            IdentificaClasse(objetoStream);
        }

        // Método recebe um objeto StreamReader, converte para String e trata
        private static void IdentificaClasse(StreamReader leitordeClasse)
        {
            string linhaTexto;
            // Precisei converter StreamReader para String para usar o método Contains.
            while ((linhaTexto = leitordeClasse.ReadLine()) != null)
            {
                // StrimgComparison faz o Contains ignorar a diferença entre maiúsculas e minúsculas
                if (linhaTexto != null && linhaTexto.Contains("class ", StringComparison.OrdinalIgnoreCase))
                {
                    // precisa identificar se  antes há palavra para modificadores do tipo public, private, protected, internal, protected internal, private protected
                    // aí preciso identificar a palavra que vem depois e imprimi-la
                    // Posso penar num molde de apresentação do tipo "Classe:, variáveis etc" 


                    // Acha onde começa a palavra class + 1 espaço (e entende o espaço como parte do que procura) na string linhaTexto. Se não achar, devolve um índice -1.
                    int indexClass = linhaTexto.IndexOf("class ", StringComparison.OrdinalIgnoreCase);

                    // Se não devolver o índice de -1 (quando não encontrada a palavra class + 1 espaço)
                    if (indexClass != -1)
                    {
                        // recebe a posição da palavra seguinte à class + 1 espaço
                        int indexInicioNome = indexClass + 6;

                        // Pega o texto a partir do índice 0 (início da linha) até à posição onde começa a palavra class
                        string antesdaClasse = linhaTexto.Substring(0, indexClass);

                        // Substring isola o restante de uma string a partir de uma dada posição
                        string depoisdaClasse = linhaTexto.Substring(indexInicioNome);
                        Console.WriteLine(antesdaClasse + " Classe: " + depoisdaClasse);
                    }
                }
            }
        }

       private static void IdentificaMetodo(StreamReader leitordeMetodo)
        {
            string linhaTexto = leitordeMetodo.ReadLine();

            // preciso pensar na condição em que o método vem com um parâmetro (parâmetro)
            if (linhaTexto.Contains("()"))
            {
                // aí preciso identificar a palavra que vem depois (até a segunda aspa) e imprimi-la
            }
        }

        /*
        só está a estrutura, não está pronto. Não funciona ainda
        private int ContaLinhas(StreamReader linhasContadas)
        {
            int quantasLinhas = 0;

            while ((quantasLinhas = linhasContadas.ReadLine()) != null)
            {
                quantasLinhas++;
            }
            return quantasLinhas;
        }
        */

    }
}