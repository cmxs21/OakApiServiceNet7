using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OAKAPI.Model
{
    public class PersonDetail
    {
        [Key] 
        public int Id { get; set; }
        public string PersonCity { get; set; }
        public DateTime Birthday { get; set; }
        [ForeignKey("Person")]
        public int PersonId { get; set; }
        public Person Person { get; set; } //One to one relationship don't need ICollection and constructor it's not necessary
    }
}
