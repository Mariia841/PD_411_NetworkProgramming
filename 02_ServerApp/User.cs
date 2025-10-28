using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

public class User
{
    public string Username { get; set; }
    public string Password { get; set; }
    public TcpClient Client { get; set; }

    public User(string username, string password, TcpClient client)
    {
        Username = username;
        Password = password;
        Client = client;
    }
}
