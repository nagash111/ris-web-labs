using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Repair> Repairs => Set<Repair>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Таблица площадок
        modelBuilder.Entity<Site>(entity =>
        {
            entity.ToTable("sites");

            entity.HasKey(e => e.Id).HasName("sites_pkey");

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Address)
                .HasColumnName("address")
                .HasMaxLength(255);

            entity.HasAlternateKey(e => e.Name)
                .HasName("sites_name_key");
        });

        // Таблица пользователей
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.FullName)
                .HasColumnName("full_name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.Email)
                .HasColumnName("email")
                .HasMaxLength(255)
                .IsRequired();

            entity.HasAlternateKey(e => e.Email)
                .HasName("users_email_key");
        });

        // Таблица заявок
        modelBuilder.Entity<Repair>(entity =>
        {
            entity.ToTable("repairs", table =>
            {
                table.HasCheckConstraint(
                    "repairs_title_length_check",
                    "char_length(title) >= 5 AND char_length(title) <= 80");

                table.HasCheckConstraint(
                    "repairs_description_length_check",
                    "char_length(description) >= 10 AND char_length(description) <= 500");

                table.HasCheckConstraint(
                    "repairs_status_check",
                    "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
            });

            entity.HasKey(e => e.Id).HasName("repairs_pkey");

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Number)
                .HasColumnName("number")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(e => e.Title)
                .HasColumnName("title")
                .HasMaxLength(80)
                .IsRequired();

            entity.Property(e => e.Description)
                .HasColumnName("description")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(e => e.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasDefaultValue("New")
                .IsRequired();

            entity.Property(e => e.SiteId)
                .HasColumnName("site_id");

            entity.Property(e => e.CreatedByUserId)
                .HasColumnName("created_by_user_id");

            entity.Property(e => e.AssigneeUserId)
                .HasColumnName("assignee_user_id");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasAlternateKey(e => e.Number)
                .HasName("repairs_number_key");

            entity.HasIndex(e => e.Status)
                .HasDatabaseName("repairs_status_idx");

            entity.HasIndex(e => e.SiteId)
                .HasDatabaseName("repairs_site_id_idx");

            entity.HasOne(e => e.Site)
                .WithMany()
                .HasForeignKey(e => e.SiteId)
                .HasConstraintName("repairs_site_fk")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.CreatedByUser)
                .WithMany()
                .HasForeignKey(e => e.CreatedByUserId)
                .HasConstraintName("repairs_created_by_user_fk")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(e => e.AssigneeUser)
                .WithMany()
                .HasForeignKey(e => e.AssigneeUserId)
                .HasConstraintName("repairs_assignee_user_fk")
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
