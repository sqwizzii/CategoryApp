using System.Collections.Generic;
using CategoryCRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace CategoryCRUD.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
    }
}
