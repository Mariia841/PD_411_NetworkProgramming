using System;

namespace _02_messenger_client.Models
{
    public class MessageInfo
    {
        public string Sender { get; set; }
        public string Content { get; set; }
        public DateTime Time { get; set; }


        public MessageInfo(string sender, string content, DateTime time)
        {
            Sender = sender;
            Content = content;
            Time = time;
        }

        public override string ToString()
        {
            return $"{Sender}: {Content} ({Time.ToShortTimeString()})";
        }

       
    }
}