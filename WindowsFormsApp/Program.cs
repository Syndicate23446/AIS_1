using System;
using System.Windows.Forms;
using DataAccessLayer;
using Model;
using Shared;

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

            var creator = new DapperUnitOfWorkCreate<Entity, GameState>(@"Data Source=(LocalDB)\MSSQLLocalDB;
                                     AttachDbFilename=D:\Files\Just Files\Работы по вузу\Архитектура\AIS_1\Database\Database1.mdf;Integrated Security=True");

            using (Logic logic = new Logic(creator))
            {
                Application.Run(new MainForm(logic));
            }
        }
    }
}
