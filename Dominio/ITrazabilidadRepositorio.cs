using System;
using System.Collections.Generic;

namespace SistemaTrazabilidadLogistica.Dominio
{
    public interface ITrazabilidadRepositorio
    {
        int Cantidad { get; }
        void InsertarOrdenado(EventoTraza evento);
        bool Eliminar(string codigoGuia, DateTime marcaTiempo);
        IEnumerable<EventoTraza> BuscarPorUbicacion(string ubicacion);
        IEnumerable<EventoTraza> BuscarPorFecha(DateTime fecha);
        IEnumerable<EventoTraza> ObtenerTodosOrdenados();
        void Limpiar();
    }
}