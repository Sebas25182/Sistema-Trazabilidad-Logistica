using System;
using System.Collections.Generic;
using SistemaTrazabilidadLogistica.Dominio;

namespace SistemaTrazabilidadLogistica.Servicios
{
    public class ServicioRastreo : IServicioRastreo
    {
        private readonly ITrazabilidadRepositorio _repositorio;

        public ServicioRastreo(ITrazabilidadRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public void RegistrarEvento(EventoTraza evento)
        {
            _repositorio.InsertarOrdenado(evento);
        }

        public bool AnularEvento(string codigoGuia, DateTime marcaTiempo)
        {
            return _repositorio.Eliminar(codigoGuia, marcaTiempo);
        }

        public IEnumerable<EventoTraza> ConsultarPorUbicacion(string ubicacion)
        {
            return _repositorio.BuscarPorUbicacion(ubicacion);
        }

        public IEnumerable<EventoTraza> ConsultarPorFecha(DateTime fecha)
        {
            return _repositorio.BuscarPorFecha(fecha);
        }

        public IEnumerable<EventoTraza> ObtenerRutaCompleta()
        {
            return _repositorio.ObtenerTodosOrdenados();
        }

        public int TotalEventos()
        {
            return _repositorio.Cantidad;
        }
    }
}
