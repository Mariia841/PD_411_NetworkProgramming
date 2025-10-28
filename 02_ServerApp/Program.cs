using System.Net;
using System.Net.Sockets;
using System.Text;


class Program
{
    static void Main(string[] args)
    {
        MessengerServer server = new MessengerServer(5000);
        server.Start();
    }
}


