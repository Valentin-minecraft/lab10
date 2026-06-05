using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.Services;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    /// <summary>
    /// Точка входа в приложение.
    /// Здесь настраивается DI-контейнер и запускается главное окно.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Провайдер сервисов — глобальный доступ к контейнеру DI.
        /// </summary>
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Создаём коллекцию сервисов (контейнер DI)
            ServiceCollection services = new ServiceCollection();

            ConfigureServices(services);

            // Строим провайдер — теперь он может создавать объекты
            ServiceProvider = services.BuildServiceProvider();

            // Получаем главное окно из контейнера (все зависимости внедрятся автоматически)
            MainWindow mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        /// <summary>
        /// Регистрация сервисов и ViewModel в DI-контейнере.
        /// Lifetime (время жизни):
        /// - Singleton: один экземпляр на всё приложение (подходит для stateless-сервисов и главного окна).
        /// - Transient: новый экземпляр при каждом запросе.
        /// </summary>
        private void ConfigureServices(ServiceCollection services)
        {
            // IDialogService — один экземпляр на всё приложение (stateless)
            services.AddSingleton<IDialogService, DialogService>();

            // MainViewModel — один экземпляр (хранит список контактов)
            services.AddSingleton<MainViewModel>();

            // MainWindow — один экземпляр (главное окно)
            services.AddSingleton<MainWindow>();
        }
    }
}