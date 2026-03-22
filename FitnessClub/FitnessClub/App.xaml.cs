using FitnessClub.Views;
using FitnessClub.Services;
using System.Windows;

namespace FitnessClub
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            this.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            bool needRelogin = true;

            while (needRelogin)
            {
                needRelogin = false; // По умолчанию выходим после MainWindow

                // 1. Авторизация
                LoginWindow login = new LoginWindow();
                bool? loginResult = login.ShowDialog();

                // Если успешно вошел
                if (loginResult == true && AuthService.CurrentUser != null)
                {
                    // 2. Главное окно
                    MainWindow main = new MainWindow();
                    main.ShowDialog();

                    // 3. Проверяем: если CurrentUser стал null (нажали "Выход"), 
                    // то нужно снова показать авторизацию
                    if (AuthService.CurrentUser == null)
                    {
                        needRelogin = true; // Показываем авторизацию снова
                    }
                    // Иначе просто закрыли крестиком - полный выход
                }
                else
                {
                    // Закрыли окно авторизации крестиком - выходим
                    break;
                }
            }

            Shutdown();
        }
    }
}