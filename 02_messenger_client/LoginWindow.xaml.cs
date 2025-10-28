using System.Configuration;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows;

namespace _02_messenger_client
{
    public partial class LoginWindow : Window
    {
        UdpClient client;
        IPEndPoint serverEndPoint;

        public LoginWindow()
        {
            InitializeComponent();
            client = new UdpClient();
            string address = ConfigurationManager.AppSettings["ServerAddress"]!;
            int port = int.Parse(ConfigurationManager.AppSettings["ServerPort"]!);
            serverEndPoint = new IPEndPoint(IPAddress.Parse(address), port);
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;
            string msg = $"<login>{username}|{password}";
            await SendMessage(msg);
        }

        private async void Register_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;
            string msg = $"<register>{username}|{password}";
            await SendMessage(msg);
        }

        private async Task SendMessage(string msg)
        {
            byte[] data = Encoding.UTF8.GetBytes(msg);
            await client.SendAsync(data, data.Length, serverEndPoint);
            var res = await client.ReceiveAsync();
            string response = Encoding.UTF8.GetString(res.Buffer);

            if (response == "<login_success>")
            {
                MainWindow main = new MainWindow();
                main.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Помилка входу або реєстрації.");
            }
        }
    }
}

