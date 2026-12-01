using System;
using System.Windows.Forms;

namespace Cukraszda_WFA
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Itt indítom el a programot és nyitom meg a főablakot.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
