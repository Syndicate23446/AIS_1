using System;
using System.Windows.Forms;
using DataAccessLayer;
using Model;

namespace WindowsFormsApp
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DatabaseInitializer.Initialize();

            var creator = new DapperUnitOfWorkCreate(@"Data Source=(LocalDB)\MSSQLLocalDB;
                                     AttachDbFilename=C:\Users\Crusia\Desktop\Лабы\AIS_1\Database\Database1.mdf;Integrated Security=True");

            using (Logic logic = new Logic(creator))
            {
                Application.Run(new MainForm(logic));
            }
        }
    }
}
