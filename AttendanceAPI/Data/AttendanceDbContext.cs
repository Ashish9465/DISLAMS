using AttendanceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AttendanceAPI.Data;

public class AttendanceDbContext : DbContext
{
    public AttendanceDbContext(DbContextOptions<AttendanceDbContext> options) : base(options) { }

    public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
    public DbSet<AttendanceVersion> AttendanceVersions { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Actor> Actors { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        modelBuilder.Entity<AttendanceRecord>()
            .HasMany(ar => ar.Versions)
            .WithOne(av => av.AttendanceRecord)
            .HasForeignKey(av => av.AttendanceRecordId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AttendanceRecord>()
            .HasMany(ar => ar.AuditLogs)
            .WithOne(al => al.AttendanceRecord)
            .HasForeignKey(al => al.AttendanceRecordId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AuditLog>()
            .HasOne(al => al.Actor)
            .WithMany(u => u.AuditLogs)
            .HasForeignKey(al => al.ActorId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
