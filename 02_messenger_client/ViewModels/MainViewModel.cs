using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using _02_messenger_client.Models;

namespace _02_messenger_client.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<MessageInfo> Messages { get; set; } = new();
        public ObservableCollection<Contact> Contacts { get; set; } = new();

        private Contact _selectedContact;
        public Contact SelectedContact
        {
            get => _selectedContact;
            set
            {
                _selectedContact = value;
                OnPropertyChanged();
                // Можна додати логіку для завантаження історії повідомлень
            }
        }

        private string _newMessage;
        public string NewMessage
        {
            get => _newMessage;
            set
            {
                _newMessage = value;
                OnPropertyChanged();
            }
        }

        public void SendMessage(string sender)
        {
            if (!string.IsNullOrWhiteSpace(NewMessage))
            {
                Messages.Add(new MessageInfo(sender, NewMessage, DateTime.Now));
                NewMessage = string.Empty;
            }
        }

        public void AddContact(string username, string displayName)
        {
            Contacts.Add(new Contact(username, displayName));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}