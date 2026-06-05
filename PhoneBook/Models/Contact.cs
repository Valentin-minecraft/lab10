using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace PhoneBook.Models
{
    public class Contact : INotifyPropertyChanged
    {
        private string _name;
        private string _phone;

        public event PropertyChangedEventHandler PropertyChanged;

        public Contact(string name, string phone)
        {
            if (!Validate(name, phone))
                throw new ArgumentException("Имя или телефон некорректны");
            _name = name;
            _phone = phone;
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Phone
        {
            get { return _phone; }
            set
            {
                if (_phone != value)
                {
                    _phone = value;
                    OnPropertyChanged();
                }
            }
        }

        public static bool Validate(string name, string phone)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;
            return Regex.IsMatch(phone, @"^\+?\d{7,}$");
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}