using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

// falta um identificador de parâmetros do método
// se eu tiver uma classe dentro de outra, o programa pega? um método dentro do metodo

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

            // Retorna um tipo específico chamado CompilationUnitSyntax. Este tipo representa explicitamente a totalidade de um ficheiro de código-fonte C#.
            CompilationUnitSyntax raiz = arvore.GetCompilationUnitRoot();

            IdentificaClasse(raiz);
        }

        private static void IdentificaClasse(CompilationUnitSyntax raiz)
        {
            // Percorre os nós que estão abaixo da raiz (pela hierarquia da árvore sintática) e devolve uma lista (bagunçada) contendo absolutamente todos os nós do arquivo (comandos if, declarações de variáveis, nomes de métodos, chaves, etc.).
            var classes = raiz.DescendantNodes()
                              .OfType<ClassDeclarationSyntax>();

            foreach (var classe in classes)
            {
                //  Método LINQ que analisa cada nó encontrado e verifica se é uma declaração de classe. Se for, ele atribui o nó à variável (local) classe e imprime.
                Console.WriteLine($"\n[Classe]: {classe.Identifier.Text}");

                IdentificaPropriedades(classe);
                IdentificaMetodos(classe);

                // POSTERIOR: chamar aqui todos os métodos que analisam as partes internas da classe, para que a análise seja dentro da propria classe que se está analisando
            }
        }

        private static void IdentificaPropriedades(ClassDeclarationSyntax classe)
        {
            // Pega apenas as propriedades declaradas diretamente dentro desta classe
            var propriedades = classe.Members.OfType<PropertyDeclarationSyntax>();

            foreach (var prop in propriedades)
            {
                Console.WriteLine($"  -> Propriedade: {prop.Type} {prop.Identifier.Text}");
            }
        }
        private static void IdentificaMetodos(ClassDeclarationSyntax classe)
        {
            var metodos = classe.Members.OfType<MethodDeclarationSyntax>();

            foreach (var metodo in metodos)
            {
                // Assim ele não imprime parênteses vazios
                Console.WriteLine($"  -> Método: {metodo.ReturnType} {metodo.Identifier.Text}{metodo.ParameterList}");

                IdentificaParametros(metodo);
            }
        }

        private static void IdentificaParametros(MethodDeclarationSyntax metodo)
        {
            // Pega a lista de parâmetros do método
            var parametros = metodo.ParameterList.Parameters;

            if (parametros.Count > 0)
            {
                Console.Write("     └─ Parâmetros: ");

                // Formata o parâmetro num formato legível
                var listaDeParametros = parametros.Select(p => $"{p.Type} {p.Identifier.Text}");

                // Une os parâmetros separados por vírgula
                Console.WriteLine(string.Join(", ", listaDeParametros));
            }
            else
            {
                Console.WriteLine("     └─ Parâmetros: Nenhum");
            }
        }
    }
}
