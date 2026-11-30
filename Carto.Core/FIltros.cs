using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Carto.Core
{
    public static class Filtros
    {
        /*
        • Contains("()"): Use se apenas quer saber se a linha atual que foi lida contém esses caracteres. Ele retorna verdadeiro (true) ou falso (false).
        • IndexOf("()"): Use se além de saber se existe, também precisa saber a posição exata (o índice) onde esses caracteres começam na linha. Se não encontrar, ele retorna -1.
        */
        public static string AplicaFiltros(string codigo)
        {
            // Recebe o texto do arquivo e pede ao Roslyn que construa uma árvore sintática.
            SyntaxTree arvore = CSharpSyntaxTree.ParseText(codigo);

            // Retorna um tipo específico chamado CompilationUnitSyntax. Este tipo representa explicitamente a totalidade de um ficheiro de código-fonte C#.
            CompilationUnitSyntax raiz = arvore.GetCompilationUnitRoot();

            return IdentificaClasse(raiz);
        }

        private static string IdentificaClasse(CompilationUnitSyntax raiz)
        {
            var sb = new StringBuilder();
            sb.AppendLine("classDiagram");

            // Percorre os nós que estão abaixo da raiz (pela hierarquia da árvore sintática) e devolve uma lista (bagunçada) contendo absolutamente todos os nós do arquivo (comandos if, declarações de variáveis, nomes de métodos, chaves, etc.).
            var classes = raiz.DescendantNodes()
                              .OfType<ClassDeclarationSyntax>();

            foreach (var classe in classes)
            {
                //  Método LINQ que analisa cada nó encontrado e verifica se é uma declaração de classe. Se for, ele atribui o nó à variável (local) classe e monta no diagrama.
                sb.AppendLine($"    class {classe.Identifier.Text} {{");

                sb.Append(IdentificaPropriedades(classe));
                sb.Append(IdentificaMetodos(classe));

                sb.AppendLine("    }");

                // POSTERIOR: chamar aqui todos os métodos que analisam as partes internas da classe, para que a análise seja dentro da propria classe que se está analisando
            }

            return sb.ToString();
        }

        private static string IdentificaPropriedades(ClassDeclarationSyntax classe)
        {
            var sb = new StringBuilder();

            // Pega apenas as propriedades declaradas diretamente dentro desta classe
            var propriedades = classe.Members.OfType<PropertyDeclarationSyntax>();

            foreach (var prop in propriedades)
            {
                sb.AppendLine($"        +{prop.Type} {prop.Identifier.Text}");
            }

            return sb.ToString();
        }

        private static string IdentificaMetodos(ClassDeclarationSyntax classe)
        {
            var sb = new StringBuilder();
            var metodos = classe.Members.OfType<MethodDeclarationSyntax>();

            foreach (var metodo in metodos)
            {
                string parametros = IdentificaParametros(metodo);

                // Formato padrão do diagrama de classes Mermaid: +NomeMetodo(parametros) TipoRetorno
                sb.AppendLine($"        +{metodo.Identifier.Text}({parametros}) {metodo.ReturnType}");
            }

            return sb.ToString();
        }

        private static string IdentificaParametros(MethodDeclarationSyntax metodo)
        {
            // Pega a lista de parâmetros do método
            var parametros = metodo.ParameterList.Parameters;

            if (parametros.Count > 0)
            {
                // Formata o parâmetro num formato legível
                var listaDeParametros = parametros.Select(p => $"{p.Type} {p.Identifier.Text}");

                // Une os parâmetros separados por vírgula
                return string.Join(", ", listaDeParametros);
            }
            else
            {
                return "";
            }
        }
    }
}
