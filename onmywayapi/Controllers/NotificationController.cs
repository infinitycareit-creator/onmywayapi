using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace onmywayapi.Controllers
{
    public class NotificationController : ApiController
    {
        private readonly FcmService _fcmService;

        public NotificationController()
        {
            // service-account.json placed in ~/App_Data folder
            string jsonPath = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/service-account.json");
            _fcmService = new FcmService("hottie-d1f0d", jsonPath);
        }

        [HttpPost]
        [Route("api/send-notification")]
        public async Task<IHttpActionResult> SendNotification(string deviceToken, string title, string body)
        {
            var result = await _fcmService.SendPushAsync(deviceToken, title, body);
            return Ok(new { success = true, response = result });
        }
    }

}