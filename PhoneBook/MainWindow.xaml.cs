using System.Windows;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Конструктор с внедрением MainViewModel.
        /// Контейнер DI автоматически передаст готовый экземпляр ViewModel.
        /// </summary>
        /// <param name="viewModel">Главная ViewModel приложения.</param>
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}