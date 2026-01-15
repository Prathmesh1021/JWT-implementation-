using JWT_implementation_.Models;
using Jwtimplementation.Models;
using Microsoft.EntityFrameworkCore;

namespace JWT_implementation_.Context
{
    public class JwtContext:DbContext
    {
        public JwtContext(DbContextOptions<JwtContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }

    }
}
