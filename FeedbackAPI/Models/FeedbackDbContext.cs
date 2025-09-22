using Microsoft.EntityFrameworkCore;

namespace FeedbackAPI.Models
{
    public class FeedbackDbContext : DbContext
    {
        public FeedbackDbContext()
        {
        }
        public FeedbackDbContext(DbContextOptions<FeedbackDbContext> options) : base(options)
        {

        }
        public DbSet<UserComments> userComments { get; set; }
        public DbSet<Users> users { get; set; }
    }


}
