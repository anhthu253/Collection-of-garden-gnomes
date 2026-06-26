using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Gnome> Gnomes { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<GnomeGroup> GnomeGroups { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<Gnome>()
            .Property(x => x.Id)
            .HasDefaultValueSql("gen_random_uuid()");

        modelBuilder.Entity<Group>()
            .Property(x => x.Id)
            .HasDefaultValueSql("gen_random_uuid()");

        modelBuilder.Entity<GnomeGroup>()
            .HasKey(gg => new { gg.GnomeId, gg.GroupId });

        modelBuilder.Entity<GnomeGroup>()
            .HasOne(gg => gg.Gnome)
            .WithMany(g => g.GnomeGroups)
            .HasForeignKey(gg => gg.GnomeId);

        modelBuilder.Entity<GnomeGroup>()
            .HasOne(gg => gg.Group)
            .WithMany(g => g.GnomeGroups)
            .HasForeignKey(gg => gg.GroupId);
    }

}