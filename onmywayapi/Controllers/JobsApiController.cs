using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;
// this namespace contains Service +

namespace onmywayapi.Controllers
{
    [RoutePrefix("api/jobsabi")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class JobsApiController : ApiController
    {
        private ONMYWAYEntities db = new ONMYWAYEntities();

        // GET api/jobsapi
        public IHttpActionResult GetJobs()
        {
            var jobs = db.Jobs
                         .OrderByDescending(j => j.PostedDate)
                         .ToList();

            return Ok(jobs);
        }

        // GET api/jobsapi/5
        public IHttpActionResult GetJob(int id)
        {
            var job = db.Jobs.FirstOrDefault(j => j.JobId == id);
            if (job == null)
                return NotFound();

            return Ok(job);
        }

        // POST api/jobsapi
        public IHttpActionResult PostJob(Job job)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            db.Jobs.Add(job);
            db.SaveChanges();

            return Ok(job);
        }
    }
}