using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;

namespace onmywayapi.Controllers
{
    [RoutePrefix("api/testimonials")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class TestimonialsController : ApiController
    {
        private ONMYWAYEntities db = new ONMYWAYEntities();

        [HttpGet]
        public IEnumerable<Testimonial> GetTestimonials()
        {
            return db.Testimonials.ToList();
        }

        [HttpPost]
        public IHttpActionResult AddTestimonial(Testimonial testimonial)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            db.Testimonials.Add(testimonial);
            db.SaveChanges();

            return Ok(testimonial);
        }

    }
}