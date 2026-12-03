using System.Collections.Generic;

namespace Carto.Core.Modelo
{
    // Representa um método de uma classe (nome, tipo de retorno e parâmetros).
    public class MetodoInfo
    {
        public string Nome { get; set; } = "";
        public string TipoRetorno { get; set; } = "";
        public List<ParametroInfo> Parametros { get; set; } = new();
    }
}
