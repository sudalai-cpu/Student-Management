using Microsoft.EntityFrameworkCore;
using StudentManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagement.Infratructure.Comman
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }



        public DbSet<Student> Student { get; set; }

        public DbSet<Department> Department { get; set; }
    }
}
