
using System.Windows;
using _02_messenger_client.ViewModels;

namespace _02_messenger_client
{
    public partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            ViewModel = new MainViewModel();
            this.DataContext = ViewModel;

            ViewModel.AddContact("maria123", "Марія");
            ViewModel.AddContact("ivan456", "Іван");
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.SendMessage("Я");
        }
    }
}