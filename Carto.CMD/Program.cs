using Carto.Core;
using System.IO;
using System.Runtime.CompilerServices; // para usar caminhos de arquivos

Console.WriteLine("Bem vindo ao Carto - Versão CMD\nDigite o endereço do arquivo por analisar");

public class validaEnderecoLocal
{
    // Caracteres inválidos (Path.GetInvalidPathChars
    /*

    
1. Verificações essenciais (Sintaxe e Segurança)

Antes de acessar o disco rígido — o que é uma operação mais lenta —, verifique se o texto faz sentido:
• Texto vazio ou nulo (string.IsNullOrWhiteSpace): Garante que o usuário não enviou apenas espaços em branco ou deixou o campo vazio.
• Caracteres inválidos (Path.GetInvalidPathChars): Verifica se o texto contém símbolos proibidos pelo sistema operacional (como <, >, |, " no Windows).
• Tamanho máximo e formato válido: Tentar resolver o caminho completo com Path.GetFullPath() dentro de um bloco try-catch pega automaticamente caminhos malformados, longos demais ou com sintaxe quebrada.
• Caminho absoluto vs. relativo (Path.IsPathRooted): Decide se você aceita apenas caminhos completos (ex: C:\pasta\arquivo.txt) ou se permite caminhos relativos (ex: .\arquivo.txt).

2. Verificações no sistema de arquivos (Disco)

Depois de garantir que o texto é um caminho válido, você confirma se ele aponta para algo real:
• Existência do arquivo (File.Exists): Verifica se o arquivo realmente está lá e se o programa tem permissão para enxergá-lo.
• Existência da pasta (Directory.Exists): Caso o endereço seja de um diretório, ou se você quiser validar se a pasta onde o arquivo será salvo já existe (usando Path.GetDirectoryName()).

3. Verificações específicas (Regras de negócio)

• Extensão permitida: Exatamente o que você já fez com Path.GetExtension(). Para deixar a função reutilizável em vários projetos, você pode passar a extensão desejada como parâmetro.
• Permissão de leitura/escrita: Tentar abrir o arquivo rapidamente ou verificar atributos (FileAttributes.ReadOnly) caso seu sistema precise alterar o arquivo depois.

    */

    public void chamaValidador(string endereco)
    {
        string entrada = Console.ReadLine();
    }

    private bool enderecoVazio(string endereco)
    {
        // insere a validação do arquivo C#, se está vazio ou não
        if (string.IsNullOrWhiteSpace(endereco))
        {
            Console.WriteLine("Endereço vazio. Envie um endereço válido.");
            return false;
        }

        else
        { 
            return true;
        }
    }
    private bool extensaoCorreta(string endereco)
    {
        // Pega a extensão do arquivo usando a classe Path (da biblioteca System.IO)
        string extensao = Path.GetExtension(endereco);

        if (string.Equals(extensao, ".cs",
                    StringComparison.OrdinalIgnoreCase))
        {
                return true;
        }
        else
        {
            Console.WriteLine("Formato inválido. Por favor, envie apenas arquivos .cs.");
            return false;
        }
    }
}
