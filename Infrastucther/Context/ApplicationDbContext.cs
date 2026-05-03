using Domain.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastucther.Context
{
    public class ApplicationDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    
        public DbSet<Category> Categories { get; set; }
        public DbSet<TechCategory> TechCategories { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<Tokens> Tokens { get; set; } 
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RequestHistory> RequestHistory { get; set; }



    }

}