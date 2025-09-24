using System.ComponentModel.DataAnnotations;

namespace OAKAPI.Model
{
    public class PersonUpdateDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Surname { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        [EmailAddress] // Valid email format 
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public string Address { get; set; }
        [Required]
        public int PositionId { get; set; }
        [Required]
        public int SalaryId { get; set; }
    }
}
