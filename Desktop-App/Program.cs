using System;
using System.Windows.Forms;

namespace Desktop_App
{
    internal static class Program
    {
        /// <summary>
        /// The main start point of the app
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainScreen());
        }
    }
}
