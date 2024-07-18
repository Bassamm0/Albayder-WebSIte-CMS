using FirebaseAdmin.Messaging;
using System.Collections.Generic;
using System.Threading.Tasks;

public class NotificationService
{
    public async Task SendNotification(string title, string body, List<string> tokens, Dictionary<string, object> data = null)
    {
        // Convert Dictionary<string, object> to IReadOnlyDictionary<string, string>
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
        Console.WriteLine($"{response.SuccessCount} messages were sent successfully");
    }
}
