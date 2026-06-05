using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    /// <summary>
    /// Главная ViewModel. Получает IDialogService через конструктор (Dependency Injection).
    /// Использует сервис для всех взаимодействий с пользователем вместо прямого MessageBox.
    /// </summary>
    public class MainViewModel : ObservableObject
    {
        // Внедрённая зависимость — сервис диалогов
        private readonly IDialogService _dialogService;

        // Коллекция контактов
        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name
        {
            get { return _name; }
            set { Set(ref _name, value); }
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get { return _phone; }
            set { Set(ref _phone, value); }
        }

        private Contact _selectedContact;
        public Contact SelectedContact
        {
            get { return _selectedContact; }
            set { Set(ref _selectedContact, value); }
        }

        // Команды
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        /// <summary>
        /// Конструктор с внедрением зависимости.
        /// Контейнер DI автоматически передаст сюда реализацию IDialogService.
        /// </summary>
        /// <param name="dialogService">Сервис для показа диалоговых окон.</param>
        public MainViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;

            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
        }

        private void AddContact()
        {
            // Валидация
            if (!Contact.Validate(Name, Phone))
            {
                _dialogService.ShowError(
                    "Имя не должно быть пустым, а телефон должен содержать минимум 7 цифр.");
                return;
            }

            // Проверка дубликата по номеру телефона
            string phoneTrimmed = Phone.Trim();
            if (Contacts.Any(c => c.Phone == phoneTrimmed))
            {
                _dialogService.ShowWarning(
                    "Контакт с номером " + Phone + " уже существует. Добавление отменено.");
                return;
            }

            Contact newContact = new Contact(Name.Trim(), phoneTrimmed);
            Contacts.Add(newContact);

            _dialogService.ShowInfo("Контакт \"" + newContact.Name + "\" успешно добавлен.");

            // Очистка полей
            Name = string.Empty;
            Phone = string.Empty;
        }

        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);
        }

        private void DeleteContact(Contact contact)
        {
            if (contact == null) return;

            // Запрос подтверждения
            bool confirmed = _dialogService.ShowConfirmation(
                "Вы действительно хотите удалить контакт \"" + contact.Name + "\"?");

            if (confirmed)
            {
                Contacts.Remove(contact);
                _dialogService.ShowInfo("Контакт \"" + contact.Name + "\" удалён.");
            }
        }

        private bool CanDeleteContact(Contact contact)
        {
            return contact != null;
        }
    }
}