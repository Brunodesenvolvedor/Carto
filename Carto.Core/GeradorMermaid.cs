using Carto.Core.Modelo;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Carto.Core
{
    // Renderizador: transforma o MODELO (dados) em texto no formato Mermaid.
    public static class GeradorMermaid
    {
        public static string Gerar(List<ClasseInfo> classes)
        {
            // Cria um objeto especializado em montar textos grandes ou que mudam muito, de forma rápida e sem gastar muita memória.
            var sb = new StringBuilder();

            // Define o diagrama de classes
            sb.AppendLine("classDiagram");

            foreach (var classe in classes)
            {
                // Abre o bloco da classe
                sb.AppendLine($"    class {classe.Nome} {{");

                foreach (var prop in classe.Propriedades)
                {
                    sb.AppendLine($"        +{prop.Tipo} {prop.Nome}");
                }

                foreach (var metodo in classe.Metodos)
                {
                    // Formato do diagrama de classes Mermaid: +NomeMetodo(parametros) TipoRetorno
                    sb.AppendLine($"        +{metodo.Nome}({FormataParametros(metodo.Parametros)}) {metodo.TipoRetorno}");
                }
                sb.AppendLine("    }");
            }
            return sb.ToString();
        }

        private static string FormataParametros(List<ParametroInfo> parametros)
        {
            // Une os parâmetros separados por vírgula, no formato "Tipo nome"
            return string.Join(", ", parametros.Select(p => $"{p.Tipo} {p.Nome}"));
        }
    }
}
