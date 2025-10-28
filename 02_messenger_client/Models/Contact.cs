namespace _02_messenger_client.Models
{
    public class Contact
    {
        public string Username { get; set; }
        public string DisplayName { get; set; }


        public Contact(string username, string displayName)
        {
            Username = username;
            DisplayName = displayName;
        }

        public override string ToString()
        {
            return DisplayName;
        }

    }
}
