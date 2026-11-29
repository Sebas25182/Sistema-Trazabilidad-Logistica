using System;
using System.Collections.Generic;
using SistemaTrazabilidadLogistica.Dominio;

namespace SistemaTrazabilidadLogistica.Adaptadores
{
    /// <summary>
    /// Adaptador comparativo: implementa la misma interfaz que
    /// <see cref="SistemaTrazabilidadLogistica.Estructuras.ListaOrdenada"/>,
    /// pero respaldado por List&lt;EventoTraza&gt; de .NET.
    /// Existe solo para el benchmark; la lógica principal del programa
    /// usa la estructura propia.
    /// </summary>
    public class ListaNativaAdaptador : ITrazabilidadRepositorio
    {
        private readonly List<EventoTraza> _eventos = new List<EventoTraza>();

        public int Cantidad => _eventos.Count;

        public void InsertarOrdenado(EventoTraza evento)
        {
            int indice = LimiteSuperior(evento);
            _eventos.Insert(indice, evento);
        }

        /// <summary>
        /// Primer índice cuyo elemento es mayor que el evento: el nuevo
        /// queda después de todos los iguales, igual que ListaOrdenada,
        /// que avanza mientras CompareTo devuelve &lt;= 0.
        /// </summary>
        private int LimiteSuperior(EventoTraza evento)
        {
            int inicio = 0;
            int fin = _eventos.Count;
            while (inicio < fin)
            {
                int medio = (inicio + fin) / 2;
                if (_eventos[medio].CompareTo(evento) <= 0)
                    inicio = medio + 1;
                else
                    fin = medio;
            }
            return inicio;
        }

        public bool Eliminar(string codigoGuia, DateTime marcaTiempo)
        {
            for (int i = 0; i < _eventos.Count; i++)
            {
                if (_eventos[i].CodigoGuia == codigoGuia &&
                    _eventos[i].MarcaTiempo == marcaTiempo)
                {
                    _eventos.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public IEnumerable<EventoTraza> BuscarPorUbicacion(string ubicacion)
        {
            foreach (var evento in _eventos)
            {
                if (evento.Ubicacion.IndexOf(ubicacion, StringComparison.OrdinalIgnoreCase) >= 0)
                    yield return evento;
            }
        }

        public IEnumerable<EventoTraza> BuscarPorFecha(DateTime fecha)
        {
            foreach (var evento in _eventos)
            {
                if (evento.MarcaTiempo.Date == fecha.Date)
                    yield return evento;
            }
        }

        public IEnumerable<EventoTraza> ObtenerTodosOrdenados()
        {
            foreach (var evento in _eventos)
            {
                yield return evento;
            }
        }

        public void Limpiar()
        {
            _eventos.Clear();
        }
    }
}
