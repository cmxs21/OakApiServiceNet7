using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OAKAPI.Model
{
    [Table("Salary")] //Forces the table name at the moment of create it and avoid plural names because of EF decide (convensions)
    public class Salary
    {
        public Salary()
        {
            Persons = new HashSet<Person>();
        }
        [Key]
        public int SalaryId { get; set; }
        [Required]
        public int Amount { get; set; }
        public virtual ICollection<Person> Persons { get; set; }
    }
}
