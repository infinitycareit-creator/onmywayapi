using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;

namespace onmywayapi.Controllers
{
    [RoutePrefix("api/RecentlyViewed")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class RecentlyViewedController : ApiController
    {
        private ONMYWAYEntities db = new ONMYWAYEntities();
        // GET: RecentlyViewed
        [HttpGet]
        public IEnumerable<RecentlyViewed> GetRecentlyViewed()
        {
            // return latest 10 (or all if you want everything)
            return db.RecentlyVieweds
                     .OrderByDescending(r => r.Id)
                     .Take(10)
                     .ToList();
        }

        // POST: api/recentlyviewed
        [HttpPost]
        public IHttpActionResult AddRecentlyViewed(RecentlyViewed rv)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            db.RecentlyVieweds.Add(rv);
            db.SaveChanges();

            return Ok(rv);
        }
    }
}