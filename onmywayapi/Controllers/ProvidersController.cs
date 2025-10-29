using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;
// this namespace contains Service 

namespace onmywayapi.Controllers
{
    [RoutePrefix("api/providers")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class ProvidersController : ApiController
    {
        // GET: Providers
        private ONMYWAYEntities db = new ONMYWAYEntities();

        // GET api/providers
        public IHttpActionResult GetProviders()
        {
            var providers = db.Providers.ToList();
            return Ok(providers);
        }

        // GET api/providers/5
        public IHttpActionResult GetProvider(int id)
        {
            var provider = db.Providers.FirstOrDefault(p => p.ProviderId == id);
            if (provider == null)
                return NotFound();

            return Ok(provider);
        }
    }
}