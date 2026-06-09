using System;
using System.Windows.Forms;

namespace SINVOICE
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            DevExpress.Utils.Paint.XPaint.ForceGDIPlusPaint();

            Application.Run(new frmLogin());
        }
    }
}
