using System;
using System.Windows.Forms;

namespace JogoPong
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Para .NET 6 / .NET 8 (padrão do Visual Studio atual):
            //ApplicationConfiguration.Initialize();

            // Caso esteja usando .NET Framework 4.8, substitua a linha acima por:
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new FormularioPrincipal());
        }
    }
}