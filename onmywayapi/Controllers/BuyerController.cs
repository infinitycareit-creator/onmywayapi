using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Http;
using System.Web.Http.Cors;
// this namespace contains Service 
namespace onmywayapi.Controllers
{
    public class BuyerController : ApiController
    {
        // GET: Buyer
        [RoutePrefix("api/Buyer")]
        [EnableCors(origins: "*", headers: "*", methods: "*")]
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
    
            private ONMYWAYEntities db = new ONMYWAYEntities();


            [HttpPost]

            public IHttpActionResult Register(UserModel model)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                try
                {
                    // Check if email already exists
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
                        Type = "Buyer",
                        area = model.area,
                        category = model.category,
                        price = model.price,
                    };

                    db.Users.Add(user);
                    db.SaveChanges();

                    return Ok(new { message = "User registered successfully" });
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }
            }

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

        // Model for API binding


    }
