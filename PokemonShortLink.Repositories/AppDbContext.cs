namespace PokemonShortLink.Repositories
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Job> Jobs => Set<Job>();
        public DbSet<PokemonResource> PokemonResources => Set<PokemonResource>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Job>(e =>
            {
                e.HasKey(j => j.Id);
                e.Property(j => j.Status).HasConversion<string>();
                e.HasOne(j => j.Resource)
                 .WithOne(r => r.Job)
                 .HasForeignKey<PokemonResource>(r => r.JobId);
            });
            modelBuilder.Entity<PokemonResource>(e =>
            {
                e.HasKey(r => r.Id);
                e.HasIndex(r => r.ShortCode).IsUnique();
                e.HasIndex(r => r.OwnerId);
                e.HasIndex(r => new { r.OwnerId, r.PokemonName });
            });
        }
    }
}
