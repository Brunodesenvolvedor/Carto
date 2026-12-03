using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Carto.Core.Modelo;
using System.Collections.Generic;
using System.Linq;

namespace Carto.Core
{
    public static class Filtros
    {
        /*
        • Contains("()"): Use se apenas quer saber se a linha atual que foi lida contém esses caracteres. Ele retorna verdadeiro (true) ou falso (false).
        • IndexOf("()"): Use se além de saber se existe, também precisa saber a posição exata (o índice) onde esses caracteres começam na linha. Se não encontrar, ele retorna -1.
        */
        public static List<ClasseInfo> Extrair(string codigo)
        {
            // Recebe o texto do arquivo e pede ao Roslyn que construa uma árvore sintática.
            var arvore = CSharpSyntaxTree.ParseText(codigo);

            // A raiz (CompilationUnitSyntax): representa a totalidade do ficheiro C#.
            var raiz = arvore.GetCompilationUnitRoot();

            return IdentificaClasses(raiz);
        }

        private static List<ClasseInfo> IdentificaClasses(CompilationUnitSyntax raiz)
        {
            var classes = new List<ClasseInfo>();

            // Percorre os nós que estão abaixo da raiz (pela hierarquia da árvore sintática) e devolve uma lista (bagunçada) contendo absolutamente todos os nós do arquivo (comandos if, declarações de variáveis, nomes de métodos, chaves, etc.).
            foreach (var classe in raiz.DescendantNodes().OfType<ClassDeclarationSyntax>())
            {
                // Monta os dados da classe
                classes.Add(new ClasseInfo
                {
                    Nome = classe.Identifier.Text,
                    Propriedades = IdentificaPropriedades(classe),
                    Metodos = IdentificaMetodos(classe)
                });
            }
            return classes;
        }

        private static List<PropriedadeInfo> IdentificaPropriedades(ClassDeclarationSyntax classe)
        {
            var propriedades = new List<PropriedadeInfo>();

            // Pega apenas as propriedades declaradas diretamente dentro desta classe
            foreach (var prop in classe.Members.OfType<PropertyDeclarationSyntax>())
            {
                propriedades.Add(new PropriedadeInfo
                {
                    Tipo = prop.Type.ToString(),
                    Nome = prop.Identifier.Text
                });
            }

            return propriedades;
        }

        private static List<MetodoInfo> IdentificaMetodos(ClassDeclarationSyntax classe)
        {
            var metodos = new List<MetodoInfo>();

            foreach (var metodo in classe.Members.OfType<MethodDeclarationSyntax>())
            {
                metodos.Add(new MetodoInfo
                {
                    Nome = metodo.Identifier.Text,
                    TipoRetorno = metodo.ReturnType.ToString(),
                    Parametros = IdentificaParametros(metodo)
                });
            }

            return metodos;
        }

        private static List<ParametroInfo> IdentificaParametros(MethodDeclarationSyntax metodo)
        {
            var parametros = new List<ParametroInfo>();

            // Pega a lista de parâmetros do método
            foreach (var p in metodo.ParameterList.Parameters)
            {
                parametros.Add(new ParametroInfo
                {
                    Tipo = p.Type?.ToString() ?? "",
                    Nome = p.Identifier.Text
                });
            }

            return parametros;
        }
    }
}
