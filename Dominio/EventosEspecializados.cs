using System;

namespace SistemaTrazabilidadLogistica.Dominio
{
    public class EventoRecepcion : EventoTraza
    {
        private string operador = "";

        public string Operador
        {
            get { return operador; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    operador = "Sucursal";
                }
                else
                {
                    operador = value.Trim();
                }
            }
        }

        public override string TipoEvento
        {
            get { return "Recepcion"; }
        }

        public EventoRecepcion(string codigoGuia, DateTime marcaTiempo, string ubicacion, string operador = "Sucursal")
            : base(codigoGuia, marcaTiempo, ubicacion)
        {
            this.Operador = operador;
        }

        public override string ObtenerDetalle()
        {
            return $"Recibido en {Ubicacion} por {operador}.";
        }
    }

    public class EventoTransito : EventoTraza
    {
        private string transporte = "";

        public string Transporte
        {
            get { return transporte; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    transporte = "Terrestre";
                }
                else
                {
                    transporte = value.Trim();
                }
            }
        }

        public override string TipoEvento
        {
            get { return "Transito"; }
        }

        public EventoTransito(string codigoGuia, DateTime marcaTiempo, string ubicacion, string transporte = "Terrestre")
            : base(codigoGuia, marcaTiempo, ubicacion)
        {
            this.Transporte = transporte;
        }

        public override string ObtenerDetalle()
        {
            return $"En camino ({transporte}) pasando por {Ubicacion}.";
        }
    }

    public class EventoAduana : EventoTraza
    {
        private string estatus = "";

        public string Estatus
        {
            get { return estatus; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    estatus = "En revision";
                }
                else
                {
                    estatus = value.Trim();
                }
            }
        }

        public override string TipoEvento
        {
            get { return "Aduana"; }
        }

        public EventoAduana(string codigoGuia, DateTime marcaTiempo, string ubicacion, string estatus = "Liberado")
            : base(codigoGuia, marcaTiempo, ubicacion)
        {
            this.Estatus = estatus;
        }

        public override string ObtenerDetalle()
        {
            return $"Aduana en {Ubicacion} - Estatus: {estatus}.";
        }
    }

    public class EventoEntrega : EventoTraza
    {
        private string quienRecibe = "";

        public string QuienRecibe
        {
            get { return quienRecibe; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    quienRecibe = "Destinatario";
                }
                else
                {
                    quienRecibe = value.Trim();
                }
            }
        }

        public override string TipoEvento
        {
            get { return "Entrega"; }
        }

        public EventoEntrega(string codigoGuia, DateTime marcaTiempo, string ubicacion, string quienRecibe = "Destinatario")
            : base(codigoGuia, marcaTiempo, ubicacion)
        {
            this.QuienRecibe = quienRecibe;
        }

        public override string ObtenerDetalle()
        {
            return $"Entregado en {Ubicacion} a {quienRecibe}.";
        }
    }
}