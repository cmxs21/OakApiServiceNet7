using Microsoft.EntityFrameworkCore;

namespace OAKAPI.Model
{
    public class APIDbContext:DbContext
    {
        public DbSet<Person> Persons { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<PersonDetail> PersonDetails { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(@"Data Source=.;Initial Catalog=OakApi;Integrated Security=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Force table names.
            modelBuilder.Entity<Salary>().ToTable("Salary");
            /*
            modelBuilder.Entity<Person>().ToTable("Person");
            modelBuilder.Entity<Position>().ToTable("Position");
            modelBuilder.Entity<Salary>().ToTable("Salary");
            modelBuilder.Entity<Department>().ToTable("Department");
            modelBuilder.Entity<PersonDetail>().ToTable("PersonDetail");
            */

            base.OnModelCreating(modelBuilder);
        }
    }
}
