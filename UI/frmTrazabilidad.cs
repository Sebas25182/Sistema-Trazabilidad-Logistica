using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaTrazabilidadLogistica.Benchmark;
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
            ActualizarLista();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtCodigoGuia, "");
            errorProvider1.SetError(txtUbicacion, "");

            if (string.IsNullOrWhiteSpace(txtCodigoGuia.Text))
            {
                errorProvider1.SetError(txtCodigoGuia, "Escribe el código de guía.");
                lblEstado.Text = "Revisa los datos.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUbicacion.Text))
            {
                errorProvider1.SetError(txtUbicacion, "Escribe la ubicación.");
                lblEstado.Text = "Revisa los datos.";
                return;
            }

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
                lblEstado.Text = "Evento agregado.";
                txtCodigoGuia.Clear();
                txtUbicacion.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                lblEstado.Text = "No se pudo agregar el evento.";
            }
        }

        private void btnBuscarUbicacion_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUbicacion.Text))
            {
                errorProvider1.SetError(txtUbicacion, "Escribe la ubicación a buscar.");
                lblEstado.Text = "Revisa los datos.";
                return;
            }

            errorProvider1.SetError(txtUbicacion, "");
            MostrarEventos(_servicio.ConsultarPorUbicacion(txtUbicacion.Text.Trim()), "Búsqueda por ubicación.");
        }

        private void btnBuscarFecha_Click(object sender, EventArgs e)
        {
            MostrarEventos(_servicio.ConsultarPorFecha(dtpMarcaTiempo.Value.Date), "Búsqueda por fecha.");
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoGuia.Text))
            {
                errorProvider1.SetError(txtCodigoGuia, "Escribe el código de guía del evento a anular.");
                lblEstado.Text = "Revisa los datos.";
                return;
            }

            errorProvider1.SetError(txtCodigoGuia, "");
            bool eliminado = _servicio.AnularEvento(txtCodigoGuia.Text.Trim().ToUpper(), dtpMarcaTiempo.Value);
            if (eliminado)
            {
                ActualizarLista();
                lblEstado.Text = "Evento anulado.";
            }
            else
            {
                lblEstado.Text = "No se encontró ese evento.";
                MessageBox.Show("No se encontró un evento con ese código y esa fecha y hora.");
            }
        }

        private void btnVerTodos_Click(object sender, EventArgs e)
        {
            ActualizarLista();
            lblEstado.Text = "Ruta completa.";
        }

        private async void btnBenchmark_Click(object sender, EventArgs e)
        {
            btnBenchmark.Enabled = false;
            lblEstado.Text = "Ejecutando benchmark, espera...";
            txtResultados.Text = "Ejecutando benchmark (n = 100, 1 000, 10 000 y 100 000; 30 repeticiones)...";

            try
            {
                List<ResultadoBenchmark> resultados = await Task.Run(() => BenchmarkTrazabilidad.Ejecutar());
                txtResultados.Text = BenchmarkTrazabilidad.Formatear(resultados);
                lblEstado.Text = $"Benchmark completado: {resultados.Count} pruebas.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Benchmark", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblEstado.Text = "El benchmark no se pudo completar.";
            }
            finally
            {
                btnBenchmark.Enabled = true;
            }
        }

        private void ActualizarLista()
        {
            MostrarEventos(_servicio.ObtenerRutaCompleta(), "Ruta actualizada.");
        }

        private void MostrarEventos(IEnumerable<EventoTraza> eventos, string mensaje)
        {
            lstRuta.Items.Clear();
            foreach (var evento in eventos)
            {
                lstRuta.Items.Add("● " + evento.ToString() + " - " + evento.ObtenerDetalle());
            }
            lblTotal.Text = $"Eventos: {_servicio.TotalEventos()}";
            lblEstado.Text = mensaje;
        }
    }
}
