using System;
using System.Collections.Generic;

namespace SistemaTrazabilidadLogistica.Dominio
{
    public interface IServicioRastreo
    {
        void RegistrarEvento(EventoTraza evento);
        bool AnularEvento(string codigoGuia, DateTime marcaTiempo);
        IEnumerable<EventoTraza> ConsultarPorUbicacion(string ubicacion);
        IEnumerable<EventoTraza> ConsultarPorFecha(DateTime fecha);
        IEnumerable<EventoTraza> ObtenerRutaCompleta();
        int TotalEventos();
    }
}