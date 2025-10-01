using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using iPalmsAccess.Entity.Models;

namespace iPalmsAccess.Entity.Context.Configurations
{
    public partial class TQCPLANConfiguration : IEntityTypeConfiguration<TQCPLAN>
    {
        public void Configure(EntityTypeBuilder<TQCPLAN> entity)
        {

            entity.HasKey(e => new { e.ID });

            entity.Property(e => e.ID)
                .IsUnicode(false);

            entity.Property(e => e.DATE).HasColumnType("datetime");

            entity.Property(e => e.MANDORID)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.LONGITUDE).HasColumnType("decimal(11, 7)");
            entity.Property(e => e.LATITUDE).HasColumnType("decimal(11, 7)");

            entity.Property(e => e.STATUS)
                .HasMaxLength(1)
                .IsUnicode(false);

            entity.Property(e => e.CREATEBY)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.CREATED).HasColumnType("datetime");

            entity.Property(e => e.UPDATEBY)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.UPDATED)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.DEVICEID)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.UPLOADED)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.MANDOR)
                .WithMany(p => p.TQCPLAN)
                .HasForeignKey(d => d.MANDORID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TQCPLAN_MEMPLOYEE");

            OnConfigurePartial(entity);
        }
        partial void OnConfigurePartial(EntityTypeBuilder<TQCPLAN> entity);
    }
}
