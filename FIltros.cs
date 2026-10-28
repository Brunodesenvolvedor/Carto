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
        public static void ChamaMetodos(string codigo)
        {
            IdentificaClasse(codigo);
        }

        private static void IdentificaClasse(string codigo)
        {
            SyntaxTree arvore = CSharpSyntaxTree.ParseText(codigo);

            SyntaxNode raiz = arvore.GetRoot();

            var classes = raiz.DescendantNodes()
                              .OfType<ClassDeclarationSyntax>();

            foreach (var classe in classes)
            {
                Console.WriteLine("Classe: " + classe.Identifier.Text);
            }
        }

        private static void IdentificaMetodo(StreamReader leitordeMetodo)
        {
            string linhaTexto = leitordeMetodo.ReadLine();

            if (linhaTexto != null && linhaTexto.Contains("()", StringComparison.OrdinalIgnoreCase))
            {
                // recebe a posição de ()
                int indexClass = linhaTexto.IndexOf("()", StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}

/*
 * O que esse código novo faz?
Vamos entender cada parte, pois esses conceitos serão importantes para o desenvolvimento do Papiro.

CSharpSyntaxTree.ParseText(codigo)

Recebe o texto do arquivo e pede ao Roslyn que construa uma árvore sintática.

arvore.GetRoot()

Obtém o nó raiz da árvore. É o ponto a partir do qual podemos percorrer a estrutura analisada.

raiz.DescendantNodes()

Percorre os nós que estão abaixo da raiz, incluindo os que estão em níveis mais profundos.

OfType<ClassDeclarationSyntax>()

Seleciona apenas os nós que representam declarações de classes C#.

Essa é a grande diferença em relação ao seu filtro anterior: você não precisa mais procurar a palavra class. O Roslyn já identificou quais elementos são declarações de classes.

classe.Identifier.Text

Obtém o nome da classe encontrada./*