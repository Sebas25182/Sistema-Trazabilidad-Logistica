using System;
using System.Collections.Generic;
using SistemaTrazabilidadLogistica.Dominio;

namespace SistemaTrazabilidadLogistica.Estructuras
{
    public class ListaOrdenada : ITrazabilidadRepositorio
    {
        private Nodo<EventoTraza> _inicio;
        public int Cantidad { get; private set; }

        public void InsertarOrdenado(EventoTraza evento)
        {
            var nuevo = new Nodo<EventoTraza>(evento);

            if (_inicio == null || evento.CompareTo(_inicio.Dato) < 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            }
            else
            {
                var actual = _inicio;
                while (actual.Siguiente != null &&
                       actual.Siguiente.Dato.CompareTo(evento) <= 0)
                {
                    actual = actual.Siguiente;
                }
                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;
            }
            Cantidad++;
        }

        public bool Eliminar(string codigoGuia, DateTime marcaTiempo)
        {
            if (_inicio == null) return false;
            if (_inicio.Dato.CodigoGuia == codigoGuia &&
                _inicio.Dato.MarcaTiempo == marcaTiempo)
            {
                _inicio = _inicio.Siguiente;
                Cantidad--;
                return true;
            }
            var actual = _inicio;
            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Dato.CodigoGuia == codigoGuia &&
                    actual.Siguiente.Dato.MarcaTiempo == marcaTiempo)
                {
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    Cantidad--;
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        public IEnumerable<EventoTraza> BuscarPorUbicacion(string ubicacion)
        {
            var actual = _inicio;
            while (actual != null)
            {
                if (actual.Dato.Ubicacion.IndexOf(ubicacion, StringComparison.OrdinalIgnoreCase) >= 0)
                    yield return actual.Dato;
                actual = actual.Siguiente;
            }
        }

        public IEnumerable<EventoTraza> BuscarPorFecha(DateTime fecha)
        {
            var actual = _inicio;
            while (actual != null)
            {
                if (actual.Dato.MarcaTiempo.Date == fecha.Date)
                    yield return actual.Dato;
                actual = actual.Siguiente;
            }
        }

        public IEnumerable<EventoTraza> ObtenerTodosOrdenados()
        {
            var actual = _inicio;
            while (actual != null)
            {
                yield return actual.Dato;
                actual = actual.Siguiente;
            }
        }

        public void Limpiar()
        {
            _inicio = null;
            Cantidad = 0;
        }
    }
}
