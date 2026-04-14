// ViewModels/MainViewModel.cs
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using PhoneBookWpf.Models;

namespace PhoneBookWpf.ViewModels
{
    /// <summary>
    /// ViewModel главного окна. Содержит данные и команды для управления телефонной книгой.
    /// Реализует INotifyPropertyChanged для автоматического обновления UI при изменении свойств.
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        // Коллекция контактов с автоматическим уведомлением об изменениях.
        public ObservableCollection<Contact> Contacts { get; set; }

        // --- Поля для нового контакта ---
        private string _newName;
        public string NewName
        {
            get => _newName;
            set { _newName = value; OnPropertyChanged(); }
        }

        private string _newPhone;
        public string NewPhone
        {
            get => _newPhone;
            set { _newPhone = value; OnPropertyChanged(); }
        }

        // Выбранный контакт для удаления.
        private Contact _selectedContact;
        public Contact SelectedContact
        {
            get => _selectedContact;
            set { _selectedContact = value; OnPropertyChanged(); }
        }

        // Команды.
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        /// <summary>
        /// Конструктор ViewModel. Инициализирует коллекцию и команды.
        /// </summary>
        public MainViewModel()
        {
            Contacts = new ObservableCollection<Contact>();
            // Добавляем демонстрационные данные.
            Contacts.Add(new Contact("Иван Петров", "+79001234567"));
            Contacts.Add(new Contact("Мария Сидорова", "84951234567"));

            // Команда добавления (без параметра).
            AddCommand = new RelayCommand(_ => AddContact(), _ => CanAddContact());

            // Команда удаления (с параметром – выбранный контакт).
            DeleteCommand = new RelayCommand(parameter => DeleteContact(parameter), parameter => CanDeleteContact(parameter));
        }

        /// <summary>
        /// Проверка возможности добавления контакта.
        /// </summary>
        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(NewName) && IsPhoneValid(NewPhone);
        }

        /// <summary>
        /// Добавление нового контакта в коллекцию.
        /// </summary>
        private void AddContact()
        {
            // Дополнительная валидация на случай, если CanAddContact пропустил.
            if (!CanAddContact())
            {
                MessageBox.Show("Имя не может быть пустым, а номер телефона должен соответствовать формату (+7XXXXXXXXXX или XXXXXXXXXX).", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newContact = new Contact(NewName.Trim(), NewPhone.Trim());
            Contacts.Add(newContact);

            // Очищаем поля ввода.
            NewName = string.Empty;
            NewPhone = string.Empty;
        }

        /// <summary>
        /// Проверка, можно ли удалить выбранный контакт.
        /// </summary>
        private bool CanDeleteContact(object parameter)
        {
            return parameter is Contact contact && Contacts.Contains(contact);
        }

        /// <summary>
        /// Удаление выбранного контакта.
        /// </summary>
        private void DeleteContact(object parameter)
        {
            if (parameter is Contact contact)
            {
                Contacts.Remove(contact);
                // Сбрасываем выделение, если удалённый контакт был выбран.
                if (SelectedContact == contact)
                    SelectedContact = null;
            }
        }

        /// <summary>
        /// Валидация номера телефона.
        /// Допустимые форматы:
        /// - +7XXXXXXXXXX (11 цифр после +7, всего 12 символов)
        /// - XXXXXXXXXX (ровно 10 цифр, код страны не указан)
        /// </summary>
        private bool IsPhoneValid(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            phone = phone.Trim();
            // Регулярное выражение: начинается с +7 и затем 10 цифр ИЛИ ровно 10 цифр.
            return Regex.IsMatch(phone, @"^\+7\d{10}$") || Regex.IsMatch(phone, @"^\d{10}$");
        }

        // Реализация INotifyPropertyChanged.
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}