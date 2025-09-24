using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OAKAPI.Model
{
    public class Position
    {
        //Create a constructor 
        public Position()
        {
            //Se inicializa Persons como un HashSet<Person> para evitar que sea null cuando accedas a él, es eficiente para colecciones sin elementos repetidos. 
            //Esto se hace porque Persons será una relación de navegación (colección de personas asociadas a ese cargo).
            Persons = new HashSet<Person>();
        }

        [Key]
        public int PositionId { get; set; }
        [Required]
        public string Name { get; set; }

        //Esto define una relación uno a muchos: Un Position puede tener muchas Person. Position (1) ←→ (*) Person
        //virtual permite Lazy Loading (si está configurado en EF Core), cargando los datos de Persons solo cuando se acceden. 
        //El tipo ICollection<T> es genérico y permite flexibilidad, pero en el constructor se inicializa como HashSet para mejorar rendimiento.
        public virtual ICollection<Person> Persons { get; set; }
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
    }
}
