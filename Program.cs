using System;
using System.Windows.Forms;
using SistemaTrazabilidadLogistica.UI;

namespace SistemaTrazabilidadLogistica
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmTrazabilidad());
        }
    }
}