using System.Collections.Generic;

namespace Carto.Core.Modelo
{
    // Representa uma classe do código C#: seu nome, propriedades e métodos.
    // Este é o "contrato" que liga a extração (Roslyn) à renderização (Mermaid).
    public class ClasseInfo
    {
        public string Nome { get; set; } = "";
        public List<PropriedadeInfo> Propriedades { get; set; } = new();
        public List<MetodoInfo> Metodos { get; set; } = new();
    }
}
