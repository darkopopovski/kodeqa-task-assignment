using kodeqa_task_assignment.Model;
using Microsoft.EntityFrameworkCore;
using System;

namespace kodeqa_task_assignment.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}
