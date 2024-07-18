using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Entity;
using LOGIC;

namespace API.Controllers
{
    [Route("api/notification")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        //private readonly LOGIC.NotificationService _notificationService;
        //public NotificationController(LOGIC.NotificationService notificationService)
        //{
        //    _notificationService = notificationService;
        //}

         private NotificationServiceLogic _LogicNotificationServiceLogic=new NotificationServiceLogic() ;
        [HttpPost("send")]
        public async Task<IActionResult> SendNotification([FromBody] NotificationRequest request)
        {
            //await _notificationService.SendNotification(request.Title, request.Body, request.Tokens, request.Data);
            await _LogicNotificationServiceLogic.SendNotification(request.Title, request.Body, request.Tokens, request.Data);
            return Ok("Notification sent successfully");
        }
    }
}

   
