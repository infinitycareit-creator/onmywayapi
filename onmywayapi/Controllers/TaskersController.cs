using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;
using onmywayapi.Models;

namespace onmywayapi.Controllers
{
    [RoutePrefix("api/taskers")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class TaskersController : ApiController
    {
        [HttpPost]
        [Route("create")]
        public IHttpActionResult Create()
        {
            try
            {
                var httpRequest = HttpContext.Current.Request;

                // Extract form fields
                string fullName = httpRequest.Form["FullName"];
                string email = httpRequest.Form["Email"];
                string phone = httpRequest.Form["Phone"];
                string serviceCategory = httpRequest.Form["ServiceCategory"];
                decimal hourlyRate = Convert.ToDecimal(httpRequest.Form["HourlyRate"]);
                string bio = httpRequest.Form["Bio"];

                // Handle photo upload
                string filePath = "";
                if (httpRequest.Files.Count > 0)
                {
                    var postedFile = httpRequest.Files[0];
                    if (postedFile != null && postedFile.ContentLength > 0)
                    {
                        string uploadsFolder = HttpContext.Current.Server.MapPath("~/Uploads");

                        // Ensure Uploads folder exists
                        if (!Directory.Exists(uploadsFolder))
                        {
                            Directory.CreateDirectory(uploadsFolder);
                        }

                        string fileName = Path.GetFileName(postedFile.FileName);
                        string fullPath = Path.Combine(uploadsFolder, fileName);

                        // Save file to physical path
                        postedFile.SaveAs(fullPath);

                        // Store relative path in DB (for frontend use)
                        filePath = "/Uploads/" + fileName;
                    }
                }

                // ✅ Use plain SQL connection string (not EF metadata one)
                string connStr = ConfigurationManager.ConnectionStrings["Taskers"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = @"INSERT INTO Taskers 
                                    (FullName, Email, Phone, ServiceCategory, HourlyRate, Bio, PhotoPath, CreatedAt)
                                    VALUES (@FullName, @Email, @Phone, @ServiceCategory, @HourlyRate, @Bio, @PhotoPath, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@ServiceCategory", serviceCategory);
                        cmd.Parameters.AddWithValue("@HourlyRate", hourlyRate);
                        cmd.Parameters.AddWithValue("@Bio", bio ?? "");
                        cmd.Parameters.AddWithValue("@PhotoPath", filePath ?? "");

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }

                return Ok(new { success = true, message = "Tasker registered successfully!" });
            }
            catch (Exception ex)
            {
                return Content(HttpStatusCode.BadRequest, new { success = false, message = ex.Message });
            }
        }
    }
}
