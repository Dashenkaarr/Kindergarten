using System;
using System.Windows.Forms;

namespace Курсовая_ПИ1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormLogin()); // Запускаем FormLogin вместо Form1
        }
    }
}