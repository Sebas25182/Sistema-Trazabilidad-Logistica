using System;

namespace SistemaTrazabilidadLogistica.Dominio
{
    public abstract class EventoTraza : IComparable<EventoTraza>
    {
        private string codigoGuia = "";
        private DateTime marcaTiempo;
        private string ubicacion = "";

        public string CodigoGuia
        {
            get { return codigoGuia; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El codigo de guia es obligatorio.");
                }
                codigoGuia = value.Trim().ToUpper();
            }
        }

        public DateTime MarcaTiempo
        {
            get { return marcaTiempo; }
            set
            {
                if (value == DateTime.MinValue)
                {
                    throw new ArgumentException("Fecha no valida.");
                }
                marcaTiempo = value;
            }
        }

        public string Ubicacion
        {
            get { return ubicacion; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Debes indicar una ubicacion.");
                }
                ubicacion = value.Trim();
            }
        }

        public abstract string TipoEvento { get; }

        protected EventoTraza(string codigoGuia, DateTime marcaTiempo, string ubicacion)
        {
            this.CodigoGuia = codigoGuia;
            this.MarcaTiempo = marcaTiempo;
            this.Ubicacion = ubicacion;
        }

        public abstract string ObtenerDetalle();

        public int CompareTo(EventoTraza? otro)
        {
            if (otro == null)
            {
                return 1;
            }

            int res = this.marcaTiempo.CompareTo(otro.marcaTiempo);
            if (res != 0)
            {
                return res;
            }

            return string.Compare(this.codigoGuia, otro.codigoGuia);
        }

        public override string ToString()
        {
            return $"[{marcaTiempo:dd/MM/yyyy HH:mm}] {TipoEvento} - {ubicacion} ({codigoGuia})";
        }
    }
}