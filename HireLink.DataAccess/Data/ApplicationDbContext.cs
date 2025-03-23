namespace HireLink.DataAccess.Data
{
	public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, FullName = "John Doe", Email = "johndoe@example.com", PasswordHash="", Role = "JobSeeker" },
                new User { UserId = 2, FullName = "Jane Smith", Email = "janesmith@example.com", PasswordHash = "", Role = "JobSeeker" },
                new User { UserId = 3, FullName = "Alice Johnson", Email = "alice@example.com", PasswordHash = "", Role = "JobSeeker" },
                new User { UserId = 4, FullName = "Bob Williams", Email = "bob@example.com", PasswordHash = "", Role = "JobSeeker" }
            );

            modelBuilder.Entity<User>()
                .Property(u => u.Status)
                .HasDefaultValue("Active");
        }
    }
}

