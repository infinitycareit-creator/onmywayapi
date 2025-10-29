using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;

namespace onmywayapi.Controllers
{
    public class DeviceController : ApiController
    {

        private ONMYWAYEntities db = new ONMYWAYEntities();
        // GET: Device
        
        [HttpPost]
        [Route("api/register-device")]
        public async Task<IHttpActionResult> RegisterDevice(DeviceTokenRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Request body is null.");

                if (string.IsNullOrEmpty(request.DeviceToken))
                    return BadRequest("DeviceToken is missing.");

                // ✅ Debug: log to verify request
                System.Diagnostics.Debug.WriteLine($"DeviceId={request.DeviceId}, Token={request.DeviceToken}");

                var device = db.DeviceTokens.FirstOrDefault(d => d.DeviceId == request.DeviceId);

                if (device != null)
                {
                    device.DeviceToken1 = request.DeviceToken;
                    device.UserId = request.UserId;
                    device.Platform = request.Platform;
                    device.UpdatedAt = DateTime.Now;
                }
                else
                {
                    device = new DeviceToken
                    {
                        DeviceId = request.DeviceId,
                        DeviceToken1 = request.DeviceToken,
                        UserId = request.UserId,
                        Platform = request.Platform,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    db.DeviceTokens.Add(device);
                }

                db.SaveChanges();

                // ✅ Test only FCM separately
                string pushResult = "";
                try
                {
                    if (!string.IsNullOrEmpty(device.DeviceToken1))
                    {
                        var path = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/service-account.json");
                        System.Diagnostics.Debug.WriteLine($"Service Account Path: {path}");

                        var fcm = new FcmService("hottie-d1f0d", path);
                        pushResult = await fcm.SendPushAsync(device.DeviceToken1, "Welcome to Hootie!", "We are excited to have you on board!");
                    }
                }
                catch (Exception exFcm)
                {
                    return Ok(new { success = false, message = "FCM failed", error = exFcm.Message, inner = exFcm.InnerException?.Message });
                }

                return Ok(new { success = true, message = "Device registered successfully", fcmResponse = pushResult });
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (ex.InnerException != null) msg += " | Inner: " + ex.InnerException.Message;

                return Ok(new { success = false, message = msg, stack = ex.StackTrace });
            }
        }


        [HttpGet]
        [Route("api/device")]
        public async Task<IHttpActionResult> device(string DeviceToken)
        {
            // ✅ Send Welcome Push Notification
                if (!string.IsNullOrEmpty(DeviceToken))
                {
                    // Initialize your FcmService (or use centralized service)
                    var fcm = new FcmService("hottie-d1f0d", System.Web.HttpContext.Current.Server.MapPath("~/App_Data/service-account.json"));

                    // Send asynchronously (fire-and-forget)
                    await fcm.SendPushAsync(DeviceToken, "Welcome to Hootie!", "We are excited to have you on board!");
                }

                return Ok(new { success = true, message = "Device registered successfully" });
            }


        [HttpGet]
        [Route("api/notify")]
        public async Task<IHttpActionResult> notify(string DeviceToken,string msg)
        {
            // ✅ Send Welcome Push Notification
            if (!string.IsNullOrEmpty(DeviceToken))
            {
                // Initialize your FcmService (or use centralized service)
                var fcm = new FcmService("hottie-d1f0d", System.Web.HttpContext.Current.Server.MapPath("~/App_Data/service-account.json"));

                // Send asynchronously (fire-and-forget)
                await fcm.SendPushAsync(DeviceToken, "Hootie!", msg);
            }

            return Ok(new { success = true, message = "Device registered successfully" });
        }

        //[HttpPost]
        //[Route("api/
        ///SaveCart")]
        //public IHttpActionResult SaveCart([FromBody] List<CartItemDto> items)
        //{

        //    if (items == null || items.Count == 0)
        //        return BadRequest("Cart is empty.");

        //    try
        //    {
        //        foreach (var item in items)
        //        {
        //            var tok = db.getdevicetokens(item.ServiceId.ToString()).ToList();
        //            foreach (var ts in tok)
        //            {
        //                string deviceToken = ts.DeviceToken;

        //                if (!string.IsNullOrEmpty(deviceToken))
        //                {
        //                    // You can call your notify API directly using HttpClient
        //                    using (var client = new HttpClient())
        //                    {
        //                        string apiUrl = $"https://yourdomain.com/api/notify?DeviceToken={deviceToken}&msg={Uri.EscapeDataString("New Cart Item Added")}";
        //                        await client.GetAsync(apiUrl);
        //                    }
        //                }
        //            }

        //                var entity = new CartItem
        //            {
        //                UserId = item.UserId,
        //                ServiceId = item.ServiceId,
        //                ServiceName = item.ServiceName,
        //                ImageUrl = item.ImageUrl,
        //                Price = item.Price,
        //                Quantity = item.Quantity,    
        //                CreatedAt=DateTime.Now
        //            };
        //            db.CartItems.Add(entity);
        //        }

        //        db.SaveChanges();
        //        return Ok(new { message = "Cart saved successfully." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return InternalServerError(ex);
        //    }
        //}

        [HttpPost]
        [Route("api/Cart/SaveCart")]
        public async Task<IHttpActionResult> SaveCart([FromBody] List<CartItemDto> items)
        {
            if (items == null || items.Count == 0)
                return BadRequest("Cart is empty.");

            try
            {
                foreach (var item in items)
                {
                    // Get all device tokens for this service
                    var tok = db.getdevicetokens(item.ServiceId.ToString()).ToList();

                    // ✅ Call notify API for each device token
                    foreach (var ts in tok)
                    {
                        string deviceToken = ts.DeviceToken;

                        if (!string.IsNullOrEmpty(deviceToken))
                        {
                            // You can call your notify API directly using HttpClient
                            using (var client = new HttpClient())
                            {
                                string apiUrl = $"https://gohootie.com/api/api/notify?DeviceToken={deviceToken}&msg={Uri.EscapeDataString("Your " + item.ServiceName + " needed on " + item.date + " " + item.time)}";

                                await client.GetAsync(apiUrl);
                            }
                        }
                    }

                    // ✅ Save cart item
                    var entity = new CartItem
                    {
                        UserId = item.UserId,
                        ServiceId = item.ServiceId,
                        ServiceName = item.ServiceName,
                        ImageUrl = item.ImageUrl,
                        Price = item.Price,
                        Quantity = item.Quantity,
                        CreatedAt = DateTime.Now,
                        sdate=item.date,
                        stime=item.time,
                        Status="new"
                        
                        
                    };

                    db.CartItems.Add(entity);
                }

                db.SaveChanges();
                return Ok(new { message = "Cart saved successfully." });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

    }



    public class CartItemDto
    {
        // ID is optional here; primary key is handled in DB
        public int ServiceId { get; set; }

        public string ServiceName { get; set; }

        public string ImageUrl { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        // Associate cart items with a logged-in user
        public int UserId { get; set; }
        public string date { get; set; }
        public string time { get; set; }
    }


    public class DeviceTokenRequest
    {
        public int? UserId { get; set; }       // Nullable
        public string DeviceId { get; set; }
        public string DeviceToken { get; set; }
        public string Platform { get; set; }   // e.g., "Android"
    }
}