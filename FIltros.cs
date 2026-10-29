using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Papiro
{
    static class Filtros
    {
        /*
        • Contains("()"): Use se apenas quer saber se a linha atual que foi lida contém esses caracteres. Ele retorna verdadeiro (true) ou falso (false).
        • IndexOf("()"): Use se além de saber se existe, também precisa saber a posição exata (o índice) onde esses caracteres começam na linha. Se não encontrar, ele retorna -1.
        */
        public static void AplicaFiltros(string codigo)
        {
            // Recebe o texto do arquivo e pede ao Roslyn que construa uma árvore sintática.
            SyntaxTree arvore = CSharpSyntaxTree.ParseText(codigo);

            // Pega o nó raiz da árvore (o arquivo como um todo) e joga numa variável
            SyntaxNode raiz = arvore.GetRoot();

            IdentificaClasse(raiz);
            IdentificaMetodos(raiz);
        }

        private static void IdentificaClasse(SyntaxNode raiz)
        {
            // Percorre os nós que estão abaixo da raiz (pela hierarquia da árvore sintática) e devolve uma lista (bagunçada) contendo absolutamente todos os nós do arquivo (comandos if, declarações de variáveis, nomes de métodos, chaves, etc.).
            var classes = raiz.DescendantNodes()
                              .OfType<ClassDeclarationSyntax>();

            foreach (var classe in classes)
            {
                //  Método LINQ que analisa cada nó encontrado e verifica se é uma declaração de classe. Se for, ele atribui o nó à variável (local) classe e imprime.
                Console.WriteLine("Classe: " + classe.Identifier.Text);
            }
        }
        private static void IdentificaMetodos(SyntaxNode raiz)
        {
            // Reutiliza a raiz, mudando apenas o filtro
            var metodos = raiz.DescendantNodes().OfType<MethodDeclarationSyntax>();
            foreach (var metodo in metodos)
            {
                Console.WriteLine("Método: " + metodo.Identifier.Text);
            }
        }
    }
}
