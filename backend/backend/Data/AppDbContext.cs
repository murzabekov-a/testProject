using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public DbSet<Submission> Submissions { get; set; }
    public DbSet<AttachmentMeta> Attachments { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}
