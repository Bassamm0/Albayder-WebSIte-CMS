using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DAL.Functions;
using Entity;

namespace LOGIC
{
    public class NotificationServiceLogic
    {

        DNotificationService dnotificationService=new DNotificationService();

        NotificationService _notificationService =new NotificationService();

        public async Task SendNotification(string title, string body, List<string> tokens, Dictionary<string, object> data)
        {
            
            await _notificationService.SendNotification(title, body, tokens, data);
        }




    }
}