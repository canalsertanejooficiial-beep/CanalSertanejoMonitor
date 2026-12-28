using System;
using System.Windows.Forms;

namespace CanalSertanejoMonitor;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (s, e) =>
        {
            MessageBox.Show(
                "Erro inesperado:\r\n\r\n" + e.Exception.Message,
                "Canal Sertanejo Monitor",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };
        Application.Run(new MainForm());
    }
}
