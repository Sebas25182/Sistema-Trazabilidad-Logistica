namespace SistemaTrazabilidadLogistica.Benchmark
{
    /// <summary>
    /// Un renglón de resultado del benchmark: promedio y mediana en
    /// milisegundos para una operación, un volumen y una implementación.
    /// </summary>
    public class ResultadoBenchmark
    {
        public string Operacion { get; init; }
        public int N { get; init; }
        public string Implementacion { get; init; }
        public double PromedioMs { get; init; }
        public double MedianaMs { get; init; }

        public override string ToString()
        {
            return $"{Operacion} | n={N} | {Implementacion} | " +
                   $"promedio: {PromedioMs:F3} ms | mediana: {MedianaMs:F3} ms";
        }
    }
}
