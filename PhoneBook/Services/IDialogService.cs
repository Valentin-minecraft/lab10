namespace PhoneBook.Services
{
    /// <summary>
    /// Интерфейс диалогового сервиса.
    /// Скрывает от ViewModel детали реализации диалоговых окон.
    /// При тестировании можно подменить реальный сервис заглушкой.
    /// </summary>
    public interface IDialogService
    {
        /// <summary>Показать информационное сообщение.</summary>
        void ShowInfo(string message);

        /// <summary>Показать предупреждение.</summary>
        void ShowWarning(string message);

        /// <summary>Показать сообщение об ошибке.</summary>
        void ShowError(string message);

        /// <summary>
        /// Запросить подтверждение (Да/Нет).
        /// Возвращает true, если пользователь нажал "Да".
        /// </summary>
        bool ShowConfirmation(string message);
    }
}