using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CourseWorkBack.Configurations;
using Microsoft.EntityFrameworkCore;
using CourseWorkBack.Models;

namespace CourseWorkBack.Data
{
    public class CourseWorkBackContext : DbContext
    {
        public readonly string _connectionString;
        public CourseWorkBackContext(DbContextOptions<CourseWorkBackContext> options)
            : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfiguration(new FullOderConfiguration());

            
            base.OnModelCreating(modelBuilder);
        }



        public DbSet<CourseWorkBack.Models.Order> Order { get; set; } = default!;


        public DbSet<CourseWorkBack.Models.FullOder> FullOder { get; set; } = default!;

        public DbSet<CourseWorkBack.Models.User> User { get; set; } = default!;
        public DbSet<CourseWorkBack.Models.Position> Position { get; set; } = default!;
        public DbSet<CourseWorkBack.Models.OrderStatus> OrderStatus { get; set; } = default!;
        public DbSet<CourseWorkBack.Models.UserType> UserType { get; set; } = default!;
        public DbSet<CourseWorkBack.Models.Review> Review { get; set; } = default!;
        public DbSet<CourseWorkBack.Models.OrderedPosition> OrderedPosition { get; set; } = default!;
        public DbSet<CourseWorkBack.Models.PositionCategory> PositionCategory { get; set; } = default!;
        public DbSet<CourseWorkBack.Models.CategoryLinks> CategoryLinks { get; set; } = default!;
    }
}
