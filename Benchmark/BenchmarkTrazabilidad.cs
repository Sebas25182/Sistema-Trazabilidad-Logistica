using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using SistemaTrazabilidadLogistica.Adaptadores;
using SistemaTrazabilidadLogistica.Dominio;
using SistemaTrazabilidadLogistica.Estructuras;

namespace SistemaTrazabilidadLogistica.Benchmark
{
    /// <summary>
    /// Compara la estructura propia (ListaOrdenada) con el adaptador
    /// nativo (ListaNativaAdaptador, con List&lt;EventoTraza&gt;).
    ///
    /// Reglas que cumple:
    /// - Se ejecuta en Release y sin depurador adjunto.
    /// - Fase de calentamiento (warm-up) antes de medir, para el JIT.
    /// - Volúmenes n = 100, 1 000, 10 000 y 100 000, con los mismos
    ///   datos y las mismas operaciones en ambas implementaciones.
    /// - 30 repeticiones por prueba; promedio y mediana por separado.
    /// - Medición con Stopwatch, sin entrada/salida dentro del bloque
    ///   medido. Las búsquedas y el recorrido usan yield, así que se
    ///   materializan con ToList() dentro del bloque medido; si no, no
    ///   se mediría nada.
    /// - Antes de medir, se valida que ambas implementaciones arrojen
    ///   exactamente la misma secuencia.
    /// </summary>
    public static class BenchmarkTrazabilidad
    {
        private static readonly int[] Tamanos = { 100, 1000, 10000, 100000 };
        private const int Repeticiones = 30;

        private static readonly string[] Ubicaciones =
            { "Acapulco", "Chilpancingo", "CDMX", "Iguala", "Taxco" };

        /// <summary>
        /// Corre el benchmark completo. Lanza InvalidOperationException
        /// si las dos implementaciones no coinciden funcionalmente.
        /// </summary>
        public static List<ResultadoBenchmark> Ejecutar()
        {
            if (!ValidarEquivalencia())
            {
                throw new InvalidOperationException(
                    "Las implementaciones no arrojan la misma secuencia. " +
                    "No se puede medir hasta corregir la diferencia.");
            }

            Calentar();

            var resultados = new List<ResultadoBenchmark>();
            foreach (int n in Tamanos)
            {
                var datos = GenerarDatos(n, 42);
                var objetivo = datos[n / 2];

                resultados.Add(Medir("Insercion", n, "Propia",
                    () => new ListaOrdenada(),
                    repo => { foreach (var e in datos) repo.InsertarOrdenado(e); }));
                resultados.Add(Medir("Insercion", n, "Nativa",
                    () => new ListaNativaAdaptador(),
                    repo => { foreach (var e in datos) repo.InsertarOrdenado(e); }));

                resultados.Add(Medir("Busqueda", n, "Propia",
                    () => Llenar(new ListaOrdenada(), datos),
                    repo => { repo.BuscarPorUbicacion("Acapulco").ToList(); }));
                resultados.Add(Medir("Busqueda", n, "Nativa",
                    () => Llenar(new ListaNativaAdaptador(), datos),
                    repo => { repo.BuscarPorUbicacion("Acapulco").ToList(); }));

                resultados.Add(Medir("Eliminacion", n, "Propia",
                    () => Llenar(new ListaOrdenada(), datos),
                    repo => { repo.Eliminar(objetivo.CodigoGuia, objetivo.MarcaTiempo); }));
                resultados.Add(Medir("Eliminacion", n, "Nativa",
                    () => Llenar(new ListaNativaAdaptador(), datos),
                    repo => { repo.Eliminar(objetivo.CodigoGuia, objetivo.MarcaTiempo); }));

                resultados.Add(Medir("Recorrido", n, "Propia",
                    () => Llenar(new ListaOrdenada(), datos),
                    repo => { repo.ObtenerTodosOrdenados().ToList(); }));
                resultados.Add(Medir("Recorrido", n, "Nativa",
                    () => Llenar(new ListaNativaAdaptador(), datos),
                    repo => { repo.ObtenerTodosOrdenados().ToList(); }));
            }
            return resultados;
        }

        /// <summary>
        /// Valida que ambas implementaciones arrojen exactamente la misma
        /// secuencia con los mismos datos. Debe ser true antes de medir.
        /// </summary>
        public static bool ValidarEquivalencia(int n = 1000)
        {
            var datos = GenerarDatos(n, 42);
            ITrazabilidadRepositorio propia = Llenar(new ListaOrdenada(), datos);
            ITrazabilidadRepositorio nativa = Llenar(new ListaNativaAdaptador(), datos);

            var secuenciaPropia = propia.ObtenerTodosOrdenados().Select(e => e.ToString());
            var secuenciaNativa = nativa.ObtenerTodosOrdenados().Select(e => e.ToString());
            return secuenciaPropia.SequenceEqual(secuenciaNativa);
        }

        /// <summary>
        /// Resultados en texto, listos para pegar en el README.
        /// </summary>
        public static string Formatear(List<ResultadoBenchmark> resultados)
        {
            var sb = new StringBuilder();
            foreach (var r in resultados)
            {
                sb.AppendLine(r.ToString());
            }
            return sb.ToString();
        }

        private static ITrazabilidadRepositorio Llenar(
            ITrazabilidadRepositorio repo, List<EventoTraza> datos)
        {
            foreach (var e in datos)
            {
                repo.InsertarOrdenado(e);
            }
            return repo;
        }

        private static ResultadoBenchmark Medir(
            string operacion, int n, string implementacion,
            Func<ITrazabilidadRepositorio> fabrica,
            Action<ITrazabilidadRepositorio> accion)
        {
            var tiempos = new List<double>(Repeticiones);
            for (int i = 0; i < Repeticiones; i++)
            {
                var repo = fabrica();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                var sw = Stopwatch.StartNew();
                accion(repo);
                sw.Stop();
                tiempos.Add(sw.Elapsed.TotalMilliseconds);
            }
            tiempos.Sort();
            double promedio = tiempos.Average();
            double mediana = (tiempos[Repeticiones / 2 - 1] + tiempos[Repeticiones / 2]) / 2.0;
            return new ResultadoBenchmark
            {
                Operacion = operacion,
                N = n,
                Implementacion = implementacion,
                PromedioMs = promedio,
                MedianaMs = mediana
            };
        }

        /// <summary>
        /// Calentamiento: ejecuta cada operación una vez en ambas
        /// implementaciones para que el JIT ya haya compilado el código
        /// cuando empiece la medición real.
        /// </summary>
        private static void Calentar()
        {
            var datos = GenerarDatos(1000, 7);
            foreach (var fabrica in new Func<ITrazabilidadRepositorio>[]
                     { () => new ListaOrdenada(), () => new ListaNativaAdaptador() })
            {
                var repo = Llenar(fabrica(), datos);
                repo.BuscarPorUbicacion("Acapulco").ToList();
                repo.BuscarPorFecha(new DateTime(2026, 11, 1)).ToList();
                repo.ObtenerTodosOrdenados().ToList();
                var objetivo = datos[datos.Count / 2];
                repo.Eliminar(objetivo.CodigoGuia, objetivo.MarcaTiempo);
            }
        }

        /// <summary>
        /// Datos deterministas: con la misma semilla siempre salen los
        /// mismos eventos, así ambas implementaciones se miden con lo mismo.
        /// Los códigos de guía son únicos, así que el orden total
        /// (fecha y luego guía) no tiene empates.
        /// </summary>
        private static List<EventoTraza> GenerarDatos(int n, int semilla)
        {
            var rnd = new Random(semilla);
            var baseFecha = new DateTime(2026, 11, 1);
            var datos = new List<EventoTraza>(n);
            for (int i = 0; i < n; i++)
            {
                string guia = "GUIA" + (100000 + i);
                DateTime fecha = baseFecha.AddMinutes(rnd.Next(0, 60 * 24 * 30));
                string ubicacion = Ubicaciones[rnd.Next(Ubicaciones.Length)];
                EventoTraza evento = rnd.Next(4) switch
                {
                    0 => new EventoRecepcion(guia, fecha, ubicacion),
                    1 => new EventoTransito(guia, fecha, ubicacion),
                    2 => new EventoAduana(guia, fecha, ubicacion),
                    _ => new EventoEntrega(guia, fecha, ubicacion),
                };
                datos.Add(evento);
            }
            return datos;
        }
    }
}
