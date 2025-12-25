using Microsoft.EntityFrameworkCore;
using SAT242516040.Entities;

namespace SAT242516040.Models.DbContexts;

public class MyDbModel_DbContext : DbContext
{
    public MyDbModel_DbContext(DbContextOptions<MyDbModel_DbContext> options)
        : base(options)
    {
    }

    public DbSet<Academician> Academicians { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Publication> Publications { get; set; }
    public DbSet<PublicationAuthor> PublicationAuthors { get; set; }

}
