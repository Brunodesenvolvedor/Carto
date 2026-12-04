namespace Carto.Core
{
    public static class ValidaExtensao
    {
        public static bool EhArquivoCSharp(string endereco)
        {
                // Pega a extensão do arquivo
                string extensao = Path.GetExtension(endereco);

                // Compara ignorando maiúsculas e minúsculas
                return string.Equals(extensao, ".cs", StringComparison.OrdinalIgnoreCase);
        }
    }
}