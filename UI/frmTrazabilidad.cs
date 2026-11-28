using System;
using System.Windows.Forms;
using SistemaTrazabilidadLogistica.Dominio;

namespace SistemaTrazabilidadLogistica.UI
{
    public partial class frmTrazabilidad : Form
    {
        private readonly IServicioRastreo _servicio;

        public frmTrazabilidad(IServicioRastreo servicio)
        {
            InitializeComponent();
            _servicio = servicio;
            cmbTipoEvento.SelectedIndex = 0;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = txtCodigoGuia.Text;
                DateTime fecha = dtpMarcaTiempo.Value;
                string ubicacion = txtUbicacion.Text;
                string tipo = cmbTipoEvento.SelectedItem?.ToString() ?? "";

                EventoTraza evento;

                if (tipo == "Recepcion")
                    evento = new EventoRecepcion(codigo, fecha, ubicacion);
                else if (tipo == "Transito")
                    evento = new EventoTransito(codigo, fecha, ubicacion);
                else if (tipo == "Aduana")
                    evento = new EventoAduana(codigo, fecha, ubicacion);
                else if (tipo == "Entrega")
                    evento = new EventoEntrega(codigo, fecha, ubicacion);
                else
                {
                    MessageBox.Show("Elige un tipo de evento.");
                    return;
                }

                _servicio.RegistrarEvento(evento);
                ActualizarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ActualizarLista()
        {
            lstRuta.Items.Clear();
            foreach (var evento in _servicio.ObtenerRutaCompleta())
            {
                lstRuta.Items.Add(evento.ToString() + " - " + evento.ObtenerDetalle());
            }
        }
        private void txtCodigoGuia_TextChanged(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}