using System.Windows;

namespace PhoneBook.Services
{
    /// <summary>
    /// Конкретная реализация IDialogService на основе стандартного MessageBox.
    /// Это единственное место в приложении, где ViewModel "касается" UI,
    /// но через абстракцию (интерфейс), а не напрямую.
    /// </summary>
    public class DialogService : IDialogService
    {
        public void ShowInfo(string message)
        {
            MessageBox.Show(
                message,
                "Информация",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        public void ShowWarning(string message)
        {
            MessageBox.Show(
                message,
                "Предупреждение",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

        public void ShowError(string message)
        {
            MessageBox.Show(
                message,
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }

        public bool ShowConfirmation(string message)
        {
            MessageBoxResult result = MessageBox.Show(
                message,
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        }
    }
}