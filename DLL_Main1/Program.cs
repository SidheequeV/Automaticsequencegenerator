using System.IO;
using TestStandAPIapplication;

namespace DLL_Main
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            Form f = new FrmMain();
            //Creating sequence file
            //first search sequence file if already present then open it else create a new one

            Application.Run(new FrmMain());





        }
    }
}