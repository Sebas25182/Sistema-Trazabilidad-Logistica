using System;
using System.Windows.Forms;
using SistemaTrazabilidadLogistica.Dominio;
using SistemaTrazabilidadLogistica.Estructuras;
using SistemaTrazabilidadLogistica.Servicios;
using SistemaTrazabilidadLogistica.UI;

namespace SistemaTrazabilidadLogistica
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            ITrazabilidadRepositorio repositorio = new ListaOrdenada();
            IServicioRastreo servicio = new ServicioRastreo(repositorio);
            Application.Run(new frmTrazabilidad(servicio));
        }
    }
}