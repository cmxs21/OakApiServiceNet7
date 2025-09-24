using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OAKAPI.Model;

namespace OAKAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            
            
            using (APIDbContext db = new APIDbContext())
            {
                var PersonList = db.Persons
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

                //Add data to table Departments 
                //Department department = new Department();
                //department.DepartmentName = "Department2"; 
                //db.Departments.Add(department);
                //db.SaveChanges(); 

                //Update data 
                //Department department = db.Departments.Find(1);
                //department.DepartmentName = "Department-1";
                //db.SaveChanges();

                //Delete data 
                //Salary salary = db.Salaries.Find(4);
                //db.Salaries.Remove(salary);
                //db.SaveChanges();
            }


            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}