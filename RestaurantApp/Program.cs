using System;
using System.Windows.Forms;

namespace RestaurantApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Application.Run(new FormMain());

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur critique: " + ex.Message + "\n\n" + ex.StackTrace);
            }
        }
    }
}
