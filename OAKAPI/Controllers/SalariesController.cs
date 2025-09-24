using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OAKAPI.Model;

namespace OAKAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalariesController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var db = new APIDbContext();

            var salariesList = db.Salaries.ToList();

            return Ok(salariesList);
        }

        [HttpPost]
        public IActionResult AddDepartment(Salary salary)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var db = new APIDbContext();

            db.Salaries.Add(salary);
            db.SaveChanges();

            return Created("", salary);
        }

        [HttpDelete("{Id}")]
        public IActionResult Delete(int Id)
        {
            var db = new APIDbContext();

            Salary salary = db.Salaries.Find(Id); 

            if (salary == null)
            {
                return NotFound();
            }

            db.Salaries.Remove(salary);
            db.SaveChanges();

            return NoContent();
        }
    }
}
