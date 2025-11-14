using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using School.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Infrastructure.Context
{
    public class SchoolContext:DbContext
    {
        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options)
        {
        }
        public DbSet<student> students { get; set; }
        public DbSet<user> users { get; set; }
        public DbSet<course> courses { get; set; }
        public DbSet<enrollment> enrollments { get; set; }
        public DbSet<subject> subjects { get; set; }
        public DbSet<teacher> teachers { get; set; }
        public DbSet<grade> grades { get; set; }
        public DbSet<coursestudent> coursestudents { get; set; }
        public DbSet<question> questions { get; set; }


        public class ApplicationContextDbFactory : IDesignTimeDbContextFactory<SchoolContext>
        {
            public SchoolContext CreateDbContext(string[] args)
            {
                var optionsBuilder = new DbContextOptionsBuilder<SchoolContext>();

                // Configure the PostgreSQL provider with the correct connection string
                var connectionString = "host=localhost:5432;database=school;Username=postgres;password=123";
                //  var connectionString = "Host=aladwaa-beta.postgres.database.azure.com;Database=teacherhub;Username=app;Password=£O7,3b1Shx{qLJJ^8;SslMode=Require";

                optionsBuilder.UseNpgsql(connectionString);

                return new SchoolContext(optionsBuilder.Options);
            }
        }
    }
}
