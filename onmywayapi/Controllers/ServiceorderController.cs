using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;
// this namespace contains Service + ONMYWAYEntities (auto-generated from EDMX)
namespace onmywayapi.Controllers
{
    public class ServiceorderController : ApiController
    {
        // GET: Serviceorder
        private ONMYWAYEntities db = new ONMYWAYEntities();

        // ✅ Fetch all cart items for the user
        [HttpGet]
        [Route("api/get-cart-items")]
        public IHttpActionResult GetCartItems(int serviceId, int userId)
        {
            try
            {
                // ✅ 1️⃣  Fetch "new" cart items (waiting to be accepted)
                var cartItems = db.CartItems
                    .Where(c => c.ServiceId == serviceId && c.Status == "new")
                    .Select(c => new
                    {
                        OrderId = c.Id,
                        c.ServiceName,
                        c.ImageUrl,
                        c.Price,
                        Date = c.sdate,
                        c.Status
                    });

                // ✅ 2️⃣  Fetch service orders for the same user
                var userOrders = db.serviceorders
                    .Where(o => o.taskerid == userId )
                    .Select(o => new
                    {
                        OrderId = o.OrderId,
                        o.ServiceName,
                        o.ImageUrl,
                        o.Price,
                        Date = o.OrderDate,
                        o.Status
                    });

                // ✅ 3️⃣  Combine both into one list
                var combinedList = cartItems
                    .Union(userOrders)
                    .OrderByDescending(x => x.Date)
                    .ToList();

                return Ok(combinedList);
            }
            catch (Exception ex)
            {
                return BadRequest("Error loading orders: " + ex.Message);
            }
        }

      

        // ✅ Accept an item → move to Orders table, delete from Cart
         
        [HttpPost]
        [Route("api/accept-order")]
        public async Task<IHttpActionResult> AcceptOrder(int id, int userid)
        {
            try
            {
                var cartItem = db.CartItems.FirstOrDefault(c => c.Id == id);
                if (cartItem == null)
                    return BadRequest("Cart item not found");

                // ✅ Create new order record
                var order = new serviceorder
                {
                    UserId = cartItem.UserId,
                    ServiceId = cartItem.ServiceId,
                    ServiceName = cartItem.ServiceName,
                    ImageUrl = cartItem.ImageUrl,
                    Price = cartItem.Price,
                    Quantity = cartItem.Quantity,
                    OrderDate = cartItem.sdate,
                    ordertime = cartItem.stime,
                    taskerid=userid,
                    Status = "Active Order"
                };

                db.serviceorders.Add(order);

                // ✅ Mark cart item as taken
                cartItem.Status = "taken";
                db.SaveChanges();

                // ✅ Get all device tokens for the customer
                var tokens = db.DeviceTokens
                    .Where(c => c.UserId == cartItem.UserId)
                    .ToList();

                var userx = db.Users.FirstOrDefault(c => c.UserId == userid);
                if (userx != null)
                {
                    string message = $"Tasker {userx.FirstName} {userx.LastName} will be available on {cartItem.sdate} {cartItem.stime}";

                    using (var client = new HttpClient())
                    {
                        foreach (var ts in tokens)
                        {
                            string deviceToken = ts.DeviceToken1;
                            if (!string.IsNullOrEmpty(deviceToken))
                            {
                                string apiUrl = $"https://gohootie.com/api/api/notify?DeviceToken={deviceToken}&msg={Uri.EscapeDataString(message)}";
                                await client.GetAsync(apiUrl);
                            }
                        }
                    }
                }

                return Ok(new { success = true, message = "Order accepted successfully!" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }


        // GET: /api/get-dashboard-summary?serviceId=123
        [HttpGet]
        [Route("api/get-dashboard-summary")]
        public IHttpActionResult GetDashboardSummary(int userid)
        {
            try
            {
                // totalBalance = sum of prices for completed orders (if none -> 0)
                var totalBalance = db.serviceorders
                    .Where(o => o.taskerid == userid && o.Status == "Completed")
                    .Sum(o => (decimal?)o.Price) ?? 0m;

                // totalJobs = total number of orders for this service provider
                var totalJobs = db.serviceorders
                    .Count(o => o.taskerid == userid);

                // completeOrders = count of orders with Status == "Completed"
                var completeOrders = db.serviceorders
                    .Count(o => o.taskerid == userid && o.Status == "Completed");

                // activeOrders = count of orders with Status indicating active (common variants)
                // adapt the status checks to the exact values you use in DB
                var activeOrders = db.serviceorders
                    .Count(o => o.taskerid == userid && (o.Status == "Active Order" || o.Status == "In Progress" || o.Status == "Accepted"));

                return Ok(new
                {
                    totalBalance,
                    totalJobs,
                    completeOrders,
                    activeOrders
                });
            }
            catch (Exception ex)
            {
                // return a 400 with error message (you can change to 500 if preferred)
                return BadRequest("Error retrieving dashboard summary: " + ex.Message);
            }
        }

    }
}