using Microsoft.EntityFrameworkCore;

namespace MMSAPI.Model
{
    public class MMSDBContext : DbContext
    {
        public MMSDBContext(DbContextOptions<MMSDBContext> options) : base(options)
        {

        }

        public DbSet<Student> Student { get; set; }
        public DbSet<Auth> loginMaster { get; set; }
        public DbSet<UserType> UserTypeMaster { get; set; }
    }
}
