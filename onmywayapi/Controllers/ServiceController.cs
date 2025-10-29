using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;
// this namespace contains Service + ONMYWAYEntities (auto-generated from EDMX)

namespace onmywayapi.Controllers
{
    [RoutePrefix("api/services")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class ServiceController : ApiController
    {
        private ONMYWAYEntities db = new ONMYWAYEntities();

        // GET: api/services
        [HttpGet]
        [Route("")]
        public IEnumerable<Service> GetServices()
        {
            return db.Services.ToList();
        }

        // GET: api/services/5
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetService(int id)
        {
            var service = db.Services.Find(id);
            if (service == null)
                return NotFound();

            return Ok(service);
        }

        // POST: api/services
        [HttpPost]
        [Route("")]
        public IHttpActionResult PostService(Service service)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            db.Services.Add(service);
            db.SaveChanges();

            return Ok(service);
        }

        // PUT: api/services/5
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult PutService(int id, Service service)
        {
            var existing = db.Services.Find(id);
            if (existing == null)
                return NotFound();

            existing.ServiceName = service.ServiceName; // update columns as needed
            db.SaveChanges();

            return Ok(existing);
        }

        // DELETE: api/services/5
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult DeleteService(int id)
        {
            var service = db.Services.Find(id);
            if (service == null)
                return NotFound();

            db.Services.Remove(service);
            db.SaveChanges();

            return Ok(service);
        }
    }
}
    