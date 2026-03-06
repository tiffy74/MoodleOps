using Microsoft.EntityFrameworkCore;
using MoodleOps.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Infrastructure.Data
{
    public class MoodleOpsDbContext : DbContext
    {
        public MoodleOpsDbContext(DbContextOptions<MoodleOpsDbContext> options) : base(options)
        {
        }

        public DbSet<OperationLog> OperationLogs => Set<OperationLog>();
        public DbSet<MoodleConnectionSetting> MoodleConnectionSettings => Set<MoodleConnectionSetting>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OperationLog>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.RequestJson).HasColumnType("nvarchar(max)");
                entity.Property(x => x.ResponseJson).HasColumnType("nvarchar(max)");
                entity.Property(x => x.Message).HasMaxLength(2000);
                entity.Property(x => x.PerformedBy).HasMaxLength(256);
                entity.Property(x => x.EntityType).HasMaxLength(100);
                entity.Property(x => x.EntityIdentifier).HasMaxLength(200);
            });

            modelBuilder.Entity<MoodleConnectionSetting>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.BaseUrl).HasMaxLength(500);
                entity.Property(x => x.Token).HasMaxLength(500);
            });
        }
    }
}
