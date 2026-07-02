using System;
using System.Windows.Forms;
using FloristeriaBridget;
using FloristeriaBridget.Forms;

namespace FloristLogin
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (FrmLogin login = new FrmLogin())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new frmMenu());
                }
            }
        }
    }
}
