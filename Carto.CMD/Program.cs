using Carto.Core;
using System.IO;
using System.Runtime.CompilerServices; // para usar caminhos de arquivos

Console.WriteLine("Bem vindo ao Carto - Versão CMD\nDigite o endereço do arquivo por analisar");

string endereco = Console.ReadLine();

bool extensaoValida = ValidaExtensao.ValidarExtensao(endereco);


public class ValidaEnderecoLocal
{
    /*

    dividir a função em valida endereço local e valida arquivo C#, extensão


2. Verificações no sistema de arquivos (Disco)

Depois de garantir que o texto é um caminho válido, você confirma se ele aponta para algo real:
• Existência do arquivo (File.Exists): Verifica se o arquivo realmente está lá e se o programa tem permissão para enxergá-lo.
• Existência da pasta (Directory.Exists): Caso o endereço seja de um diretório, ou se você quiser validar se a pasta onde o arquivo será salvo já existe (usando Path.GetDirectoryName()).

3. Verificações específicas (Regras de negócio)

• Extensão permitida: Exatamente o que você já fez com Path.GetExtension(). Para deixar a função reutilizável em vários projetos, você pode passar a extensão desejada como parâmetro.
• Permissão de leitura/escrita: Tentar abrir o arquivo rapidamente ou verificar atributos (FileAttributes.ReadOnly) caso seu sistema precise alterar o arquivo depois.

    ordem:
    ChamaValidadores()
    EnderecoEstaVazio()

    */




    public void ValidarEndereco(string endereco)
    {
        Console.WriteLine("Digite o endereço do arquivo a ser analisado\nNota: esse caminho precisa ser absoluto (ex: C:\\pasta\\arquivo.cs) e não relativo (ex: .\\arquivo.cs).");
        string entrada = Console.ReadLine();


        bool naoVazio = EnderecoNaoVazio(entrada);

        if (naoVazio = true)
        {

        }
        else
        {
            Console.WriteLine("Endereço vazio. Envie um endereço válido.");
        }

        bool absoluto = EnderecoAbsoluto(entrada);

        if (absoluto = true)
        {

        }
        else
        {
            Console.WriteLine("O endereço precisa ser absoluto (ex: C:\\pasta\\arquivo.cs) e não relativo (ex: .\\arquivo.cs).");
        }
    }

    private bool EnderecoNaoVazio(string endereco)
    {
        if (string.IsNullOrWhiteSpace(endereco))
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    private bool CaracteresValidos(string endereco)
    {
        // Separa o endereço em dois: o caminho da pasta e o nome do arquivo, pois o GetInvalidPathChars não pega * e ? mesmo eles sendo proibidos em nomes de pastas e arquivos. 
        string pasta = Path.GetDirectoryName(endereco);
        string arquivo = Path.GetFileName(endereco);

        // GetInvalid... retorna um array de char com os caracteres inválidos para pastas/caminhos
        char[] invalidosPasta = Path.GetInvalidPathChars();

        // GetInvalidFile... retorna um array de char com os caracteres inválidos para nomes de arquivos
        char[] invalidosArquivo = Path.GetInvalidFileNameChars();

        // lambda: um foreach que percorre os caracteres (c, um char) de 'pasta' e verifica se ele estão em 'invalidosPasta'
        bool pastaInvalida = pasta.Any(c => invalidosPasta.Contains(c));

        // lambda: percorre os caracteres (c, um char) de 'arquivo' e verifica se eles estão em 'invalidosArquivo'
        bool arquivoInvalido = arquivo.Any(c => invalidosArquivo.Contains(c));

        // Retorna true se pelo menos um dos dois (pasta ou arquivo) tiver caractere inválido
        return pastaInvalida || arquivoInvalido;
    }

        private bool EnderecoAbsoluto(string endereco)
    {
        // IsPathRooted retorna true se for absoluto (ex: "C:\Pasta\arquivo.txt")
        return Path.IsPathRooted(endereco);
    }
}
