using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OAKAPI.Model;

namespace OAKAPI.Controllers
{
    [EnableCors]
    [Route("api/[controller]")]
    [ApiController]
    public class PersonsController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() //Can be called too as GetPersons() 
        {
            var db = new APIDbContext();
            //var personsList = db.Persons.ToList();
            var personsList = db.Persons
                .Include(x => x.Salary)
                .Include(x => x.Position)
                .ThenInclude(x => x.Department)
                .Select(x => new PersonAll()
                {
                    Id = x.Id,
                    Name = x.Name,
                    PositionName = x.Position.Name,
                    Salary = x.Salary.Amount,
                    DepartmentName = x.Position.Department.DepartmentName
                })
                .ToList();

            return Ok(personsList);
        }

        [HttpGet("{Id}")]
        public IActionResult Get(int id)
        {
            var db = new APIDbContext();

            Person person = db.Persons.FirstOrDefault(x => x.Id == id);

            if (person == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(person);
            }
        }

        [HttpPost]
        //public IActionResult Post(Person person) //Replace with Dto model, to save data without expossing other data and becouse of dependencies data Required error.
        public IActionResult Post(PersonCreateDto personCreateDto) //PersonCreateDto.cs, model created to use here. 
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var db = new APIDbContext();

            var person = new Person
            {
                Name = personCreateDto.Name,
                Surname = personCreateDto.Surname,
                Age = personCreateDto.Age,
                Email = personCreateDto.Email,
                Password = personCreateDto.Password,
                Address = personCreateDto.Address,
                PositionId = personCreateDto.PositionId,
                SalaryId = personCreateDto.SalaryId
            };

            db.Persons.Add(person);
            db.SaveChanges();

            return Created("", person);
        }

        [HttpPut]
        //public IActionResult UpdatePerson(Person person) //Replace with Dto model, to save data without expossing other data and becouse of dependencies data Required error.
        public IActionResult Put(PersonUpdateDto personDto) 
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var db = new APIDbContext();

            var personCurrent = db.Persons.FirstOrDefault(x => x.Id == personDto.Id);

            if (personCurrent == null)
            {
                return BadRequest();
            }

            personCurrent.Address = personDto.Address;
            personCurrent.Age = personDto.Age;
            personCurrent.Email = personDto.Email;
            personCurrent.Name = personDto.Name;
            personCurrent.Surname = personDto.Surname;
            personCurrent.Password = personDto.Password;
            personCurrent.PositionId = personDto.PositionId;
            personCurrent.SalaryId = personDto.SalaryId;

            db.SaveChanges();

            return NoContent();
        }

        [HttpPost("uploadfile")]
        public async Task<IActionResult> UploadFile([FromForm] IFormFile file)
        {
            string fileName = Guid.NewGuid().ToString() + file.FileName;
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/" + fileName);

            //FileStream stream = new FileStream(filePath, FileMode.Create);
            using var stream = new FileStream(filePath, FileMode.Create); //Best practice to free memory. 

            await file.CopyToAsync(stream);

            return Created("", null);
        }
    }
}
