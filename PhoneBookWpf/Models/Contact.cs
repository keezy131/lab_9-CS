// Models/Contact.cs
namespace PhoneBookWpf.Models
{
    /// <summary>
    /// Модель контакта, представляющая запись в телефонной книге.
    /// </summary>
    public class Contact
    {
        /// <summary>
        /// Имя контакта.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Номер телефона контакта.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Конструктор для создания нового контакта.
        /// </summary>
        /// <param name="name">Имя контакта.</param>
        /// <param name="phone">Номер телефона.</param>
        public Contact(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }
    }
}