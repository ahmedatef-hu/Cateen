using Microsoft.EntityFrameworkCore;

namespace Canteen.Models
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDBContext()
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<User>()
                .HasMany(o => o.orders)
                .WithOne(u => u.User)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<User>()
                .HasMany(o => o.Staffs)
                .WithOne(u => u.User)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<User>()
                .HasMany(o => o.foodItems)
                .WithOne(u => u.User)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Staff>()
                .HasMany(o => o.orders)
                .WithOne(u => u.staff)
                .HasForeignKey(o => o.StaffId)
                .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<FoodItem>()
                .HasMany(o => o.orders)
                .WithOne(u => u.fooditem)
                .HasForeignKey(o => o.FoodItemId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
