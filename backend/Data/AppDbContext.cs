using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Site>(entity =>
        {
            entity.ToTable("sites");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasColumnName("description")
                .HasMaxLength(500);

            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.FullName)
                .HasColumnName("full_name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasColumnName("email")
                .HasMaxLength(150)
                .IsRequired();

            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("tickets", table =>
            {
                table.HasCheckConstraint(
                    "tickets_title_check",
                    "char_length(title) BETWEEN 5 AND 80");

                table.HasCheckConstraint(
                    "tickets_description_check",
                    "char_length(description) BETWEEN 10 AND 500");

                table.HasCheckConstraint(
                    "tickets_status_check",
                    "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
            });

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Number).HasColumnName("number");
            entity.Property(x => x.Title)
                .HasColumnName("title")
                .HasMaxLength(80)
                .IsRequired();

            entity.Property(x => x.SiteId).HasColumnName("site_id");

            entity.Property(x => x.Description)
                .HasColumnName("description")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasDefaultValue("New")
                .IsRequired();

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp without time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.CreatedByUserId)
                .HasColumnName("created_by_user_id");

            entity.Property(x => x.AssigneeUserId)
                .HasColumnName("assignee_user_id");

            entity.HasIndex(x => x.Number).IsUnique();

            entity.HasIndex(x => x.Status)
                .HasDatabaseName("tickets_status_idx");

            entity.HasIndex(x => x.SiteId)
                .HasDatabaseName("tickets_site_id_idx");

            entity.HasOne(x => x.Site)
                .WithMany(x => x.Tickets)
                .HasForeignKey(x => x.SiteId);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedTickets)
                .HasForeignKey(x => x.CreatedByUserId);

            entity.HasOne(x => x.AssigneeUser)
                .WithMany(x => x.AssignedTickets)
                .HasForeignKey(x => x.AssigneeUserId)
                .IsRequired(false);
        });
    }
}