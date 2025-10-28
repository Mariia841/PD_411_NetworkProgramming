using System.Net;
using System.Net.Sockets;
using System.Text;

class MessengerServer
{
    private TcpListener listener;
    private UserManager userManager = new UserManager();

    public MessengerServer(int port)
    {
        listener = new TcpListener(IPAddress.Any, port);
    }

    public void Start()
    {
        listener.Start();
        Console.WriteLine("Server started...");

        while (true)
        {
            TcpClient client = listener.AcceptTcpClient();
            Task.Run(() => HandleClient(client));
        }
    }

    private void HandleClient(TcpClient client)
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[4096];
        int bytesRead = stream.Read(buffer, 0, buffer.Length);
        string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);

        string[] parts = request.Split('|');
        string command = parts[0];

        switch (command)
        {
            case "register":
                if (userManager.Register(parts[1], parts[2], client))
                    Send(stream, "register_success");
                else
                    Send(stream, "register_fail");
                break;

            case "login":
                var user = userManager.Login(parts[1], parts[2]);
                if (user != null)
                    Send(stream, "login_success");
                else
                    Send(stream, "login_fail");
                break;

            case "message":
                var receiver = userManager.GetUser(parts[2]);
                if (receiver != null)
                {
                    Send(receiver.Client.GetStream(), $"message|{parts[1]}|{parts[3]}");
                    Send(stream, "message_sent");
                }
                else
                    Send(stream, "user_not_found");
                break;

            default:
                Send(stream, "unknown_command");
                break;
        }
    }

    private void Send(NetworkStream stream, string response)
    {
        byte[] data = Encoding.UTF8.GetBytes(response);
        stream.Write(data, 0, data.Length);
    }
}
