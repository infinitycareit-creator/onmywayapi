using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Http;
using System.Web.Http.Cors;

namespace onmywayapi.Controllers
{
    [RoutePrefix("api/users")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class UserController : ApiController
    {
        private ONMYWAYEntities db = new ONMYWAYEntities();

        // === Register (keep as is) ===
        [HttpPost]
        public IHttpActionResult Register(UserModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                if (db.Users.Any(u => u.Email == model.Email))
                    return BadRequest("Email already registered.");

                var user = new User
                {
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Phone = model.Phone,
                    PasswordHash = HashPassword(model.Password),
                    IsSoleProprietor = model.IsSoleProprietor,
                    AcceptedTerms = model.AcceptedTerms,
                    CreatedAt = DateTime.Now,
                    Type = "Seller",
                    area = model.area,
                    category = model.category,
                    price = model.price,
                };

                db.Users.Add(user);
                db.SaveChanges();

                return Ok(new { message = "User registered successfully", userId = user.UserId });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // === Login ===
        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login(UserModel model)
        {
            if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
                return BadRequest("Email and Password required.");

            string hashed = HashPassword(model.Password);
            var user = db.Users.FirstOrDefault(u => u.Email == model.Email && u.PasswordHash == hashed);

            if (user == null)
                return Unauthorized();

            return Ok(new
            {
                user.UserId,
                user.Email,
                user.FirstName,
                user.LastName,
                user.Type
            });
        }

        // === Profile ===
        [HttpGet]
        [Route("{id}/profile")]
        public IHttpActionResult Profile(int id)
        {
            var user = db.Users
                .Where(u => u.UserId == id)
                .Select(u => new
                {
                    u.UserId,
                    u.Email,
                    u.FirstName,
                    u.LastName,
                    u.Phone,
                    u.Type,
                    u.area,
                    u.category,
                    u.price,
                    u.Rating,
                    u.profilephoto
                })
                .FirstOrDefault();

            if (user == null) return NotFound();
            return Ok(user);
        }

        // === Wallet ===
        [HttpGet]
        [Route("{id}/wallet")]
        public IHttpActionResult Wallet(int id)
        {
            var wallet = db.Wallets.FirstOrDefault(w => w.UserId == id);

            if (wallet == null)
                return Ok(new { UserId = id, Balance = 0.0m, UpdatedAt = DateTime.Now });

            return Ok(new
            {
                wallet.UserId,
                wallet.Balance,
                wallet.UpdatedAt
            });
        }

        // === Notifications ===
        [HttpGet]
        [Route("{id}/notifications")]
        public IHttpActionResult Notifications(int id)
        {
            var notifs = db.Notifications
                .Where(n => n.UserId == id)
                .OrderByDescending(n => n.CreatedAt)
                .Take(10)
                .Select(n => new
                {
                    n.NotificationId,
                    n.Message,
                    n.IsRead,
                    n.Comment,
                    n.icon,
                    n.CreatedAt
                })
                .ToList();

            return Ok(notifs);
        }



        // === Notifications ===
        [HttpGet]
        [Route("{id}/transactions")]
        public IHttpActionResult transactions(int id)
        {
            var notifs = db.Transacations
                .Where(n => n.UserId == id)
                .OrderByDescending(n => n.CreatedAt)
                .Take(10)
                .Select(n => new
                {
                    n.TransacationId,
                    n.Message,
                    n.IsRead,
                    n.Comment,
                    n.icon,
                    n.Amt,
                    n.Type,
                    n.CreatedAt
                })
                .ToList();

            return Ok(notifs);
        }
        // === Password hashing helper ===
        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }

    // Keep your UserModel class
    public class UserModel
    {
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public bool IsSoleProprietor { get; set; }
        public bool AcceptedTerms { get; set; }
        public string area { get; set; }
        public string category { get; set; }
        public string price { get; set; }
    }
}
