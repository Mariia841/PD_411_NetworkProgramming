using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace _02_messenger_client.Services
{
    public class NetworkService
    {
        private readonly UdpClient client;
        private readonly IPEndPoint serverEndPoint;

        public NetworkService(string serverAddress, int serverPort)
        {
            client = new UdpClient();
            serverEndPoint = new IPEndPoint(IPAddress.Parse(serverAddress), serverPort);
        }

        public async Task SendMessageAsync(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            await client.SendAsync(data, data.Length, serverEndPoint);
        }

        public async Task<string> ReceiveMessageAsync()
        {
            var result = await client.ReceiveAsync();
            return Encoding.UTF8.GetString(result.Buffer);
        }
    }
}