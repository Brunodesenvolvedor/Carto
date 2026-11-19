using System.Text;

// É uma sintaxe que produz diagramas
public class GeradorMermaid
{
    public string GerarDiagramaClasses(string nomeClasse, List<string> metodos)
    {
        // Cria um objeto especializado em montar textos grandes ou que mudam muito de forma rápida e sem gastar muita memória (substitui o string, no caso)
        var sb = new StringBuilder();

        // Define que será um diagrama de classes
        sb.AppendLine("classDiagram");

        // Abre o bloco da classe
        sb.AppendLine($"    class {nomeClasse} {{");

        // Adiciona cada método dentro da caixa da classe
        foreach (var metodo in metodos)
        {
            sb.AppendLine($"        +{metodo}()");
        }

        sb.AppendLine("    }");

        return sb.ToString();
    }
}
