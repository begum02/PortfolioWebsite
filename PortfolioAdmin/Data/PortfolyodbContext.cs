using Microsoft.EntityFrameworkCore;

namespace PortfolioAdmin.Data
{
    public class PortfolyodbContext : DbContext
    {
        public PortfolyodbContext(DbContextOptions<PortfolyodbContext> options)
            : base(options)
        {
        }

        public DbSet<SkillCategoriesTable> SkillCategories { get; set; } = null!;
        public DbSet<ProjectCategoriesTable> ProjectCategories { get; set; } = null!;
        public DbSet<SkillsTable> Skills { get; set; } = null!;
        public DbSet<ProjectsTable> Projects { get; set; } = null!;
        public DbSet<ServicesTable> Services { get; set; } = null!;
        public DbSet<MessagesTable> Messages { get; set; } = null!;
        public DbSet<ExperiencesTable> Experiences { get; set; } = null!;
        public DbSet<TechStackTable> TechStacks { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=localhost;Database=PortfolioDbCase;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SkillCategoriesTable>(entity =>
            {
                entity.ToTable("SkillCategoriesTable");
                entity.HasMany(e => e.Skills)
                      .WithOne(e => e.Category)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<SkillsTable>(entity =>
            {
                entity.ToTable("SkillsTable");
                entity.HasOne(e => e.Category)
                      .WithMany(e => e.Skills)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ProjectCategoriesTable>(entity =>
            {
                entity.ToTable("ProjectCategoriesTable");
                entity.HasMany(e => e.Projects)
                      .WithOne(e => e.Category)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<ProjectsTable>(entity =>
            {
                entity.ToTable("ProjectsTable");
                entity.HasOne(e => e.Category)
                      .WithMany(e => e.Projects)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<TechStackTable>(entity =>
            {
                entity.ToTable("TechStackTable");
                entity.HasMany(e => e.Projects)
                      .WithMany(e => e.TechStacks);
            });

            modelBuilder.Entity<ExperiencesTable>(entity =>
            {
                entity.ToTable("ExperiencesTable", t =>
                {
                    t.HasCheckConstraint(
                        "CK_Experiences_Current_EndDate",
                        "(IsCurrent = 1 AND EndDate IS NULL) OR (IsCurrent = 0 AND EndDate IS NOT NULL)");
                });
            });

            modelBuilder.Entity<MessagesTable>(entity =>
            {
                entity.ToTable("MessagesTable");
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<ServicesTable>()
    .HasIndex(x => x.Name)
    .IsUnique();
        
    }
    }
}
