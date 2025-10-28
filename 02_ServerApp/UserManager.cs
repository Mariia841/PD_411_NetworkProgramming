using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

public class UserManager
{
    private List<User> users = new List<User>();

    public bool Register(string username, string password, TcpClient client)
    {
        if (users.Any(u => u.Username == username)) return false;
        users.Add(new User(username, password, client));
        return true;
    }

    public User? Login(string username, string password)
    {
        return users.FirstOrDefault(u => u.Username == username && u.Password == password);
    }

    public User? GetUser(string username)
    {
        return users.FirstOrDefault(u => u.Username == username);
    }

    public List<User> GetAllUsers() => users;
}
