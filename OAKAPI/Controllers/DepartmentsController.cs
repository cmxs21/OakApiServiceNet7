using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OAKAPI.Model;

namespace OAKAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var db = new APIDbContext();
            var departmentsList = db.Departments.ToList();

            //returns code types //NotFound(); //Created(); //Ok(); //Etc...
            return Ok(departmentsList);
        }

        [HttpGet("{Id}")]
        public IActionResult Get(int id)
        {
            var db = new APIDbContext();

            Department department = db.Departments.Find(id);

            if (department == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(department);
            }
        }

        [HttpPost]
        public IActionResult AddDepartment(Department department)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var db = new APIDbContext();

            db.Departments.Add(department);
            db.SaveChanges();

            return Created("", department);
        }

        [HttpPut]
        public IActionResult PutDepartment(Department department)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var db = new APIDbContext();

            Department updateDepartment = db.Departments.Find(department.DepartmentId);
            if (updateDepartment == null)
            {
                return BadRequest();
            }

            updateDepartment.DepartmentName = department.DepartmentName;
            db.SaveChanges();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int Id)
        {
            var db = new APIDbContext();

            Department department = db.Departments.Find(Id); 

            if (department == null)
            {
                return NotFound();
            }
            else
            {
                db.Departments.Remove(department);
                db.SaveChanges();
                return NoContent();
            }
        }
    }
}
