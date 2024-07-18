using FirebaseAdmin.Messaging;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LOGIC
{
    public class NotificationService
    {
        public async Task<bool> SendNotification(string title, string body, List<string> tokens, Dictionary<string, object> data = null)
        {
            // Convert Dictionary<string, object> to IReadOnlyDictionary<string, string>
            bool result = false;
            var stringData = new Dictionary<string, string>();
            if (data != null)
            {
                foreach (var kvp in data)
                {
                    stringData.Add(kvp.Key, kvp.Value.ToString());
                }
            }

            var message = new MulticastMessage()
            {
                Tokens = tokens,
                Notification = new Notification()
                {
                    Title = title,
                    Body = body,
                },
                Data = stringData // Assign converted data here
            };

            var response = await FirebaseMessaging.DefaultInstance.SendMulticastAsync(message);
            result = true; 
            Console.WriteLine($"{response.SuccessCount} messages were sent successfully");
            return result;
        }
    }
}