using Microsoft.EntityFrameworkCore;
using PlacementAPI.Models;

namespace PlacementAPI.Data
{
    public class PlacementDbContext : DbContext
    {
        public PlacementDbContext(DbContextOptions<PlacementDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<InterviewExperience> InterviewExperiences => Set<InterviewExperience>();
        public DbSet<Resource> Resources => Set<Resource>();
        public DbSet<Guideline> Guidelines => Set<Guideline>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Answer> Answers => Set<Answer>();
        public DbSet<Bookmark> Bookmarks => Set<Bookmark>();
        public DbSet<Subscription> Subscriptions => Set<Subscription>();
        public DbSet<PremiumFeatureAccess> PremiumFeatureAccesses => Set<PremiumFeatureAccess>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            builder.Entity<InterviewExperience>().HasOne(e => e.User).WithMany(u => u.Experiences).OnDelete(DeleteBehavior.Cascade);
            builder.Entity<Question>().HasOne(q => q.User).WithMany(u => u.Questions).OnDelete(DeleteBehavior.Cascade);
            builder.Entity<Answer>().HasOne(a => a.Question).WithMany(q => q.Answers).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
