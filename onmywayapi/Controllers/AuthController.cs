using System;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Security.Cryptography;
using System.Text;

namespace onmywayapi.Controllers
{
    [RoutePrefix("api")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class AuthController : ApiController
    {
        private readonly ONMYWAYEntities db = new ONMYWAYEntities(); // your EDMX context

        // ✅ SHA256 hashing helper
        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        // ✅ SignIn API
        // POST: api/signin
        [HttpPost]
        [Route("signin")]
        public IHttpActionResult SignIn(LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                return BadRequest("Email and Password are required");

            try
            {
                // find user by email
                var user = db.Users.FirstOrDefault(u => u.Email == request.Email);
                if (user == null)
                    return Unauthorized();

                // hash the entered password
                string enteredHash = ComputeSha256Hash(request.Password);

                // compare with stored hash
                if (!string.Equals(user.PasswordHash, enteredHash, StringComparison.OrdinalIgnoreCase))
                    return Unauthorized();

                // success → return user details (without password)
                var response = new
                {
                    user.UserId,
                    user.Email,
                    user.FirstName,
                    user.LastName,
                    user.Type,   // "Buyer" or "Seller"
                    user.Phone,
                    user.IsSoleProprietor,
                    user.AcceptedTerms,
                    user.CreatedAt
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }

    // ✅ DTO class for login request
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
