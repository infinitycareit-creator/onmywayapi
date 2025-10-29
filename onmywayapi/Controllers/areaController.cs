using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;
// this namespace contains Service 

namespace onmywayapi.Controllers
{
    [RoutePrefix("api/Areas")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class areaController : ApiController
    {
        // GET: area
        private ONMYWAYEntities db = new ONMYWAYEntities();

        // GET api/providers
        public IHttpActionResult Getarea()
        {
            var providers = db.Areas.ToList();
            return Ok(providers);
        }

        // GET api/providers/5
        public IHttpActionResult Getarea(int id)
        {
            var provider = db.Areas.FirstOrDefault(p => p.Id == id);
            if (provider == null)
                return NotFound();

            return Ok(provider);
        }
    }
}