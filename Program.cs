using System;
using System.Windows.Forms;

namespace minimartMIS
{
    class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmminimart()); // start FormLogin instead of FomPOS
        }
    }
}