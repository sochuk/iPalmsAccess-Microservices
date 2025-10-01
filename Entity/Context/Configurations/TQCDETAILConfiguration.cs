using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using iPalmsAccess.Entity.Models;

namespace iPalmsAccess.Entity.Context.Configurations
{
    public partial class TQCDETAILConfiguration : IEntityTypeConfiguration<TQCDETAIL>
    {
        public void Configure(EntityTypeBuilder<TQCDETAIL> entity)
        {
            entity.HasKey(e => new { e.ID });

            entity.Property(e => e.ID)
                .IsUnicode(false);

            entity.Property(e => e.DESCRIPTION)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.Property(e => e.ITEMID)
                .IsRequired()
                .HasMaxLength(31)
                .IsUnicode(false);

            entity.Property(e => e.LONGITUDE).HasColumnType("decimal(11, 7)");
            entity.Property(e => e.LATITUDE).HasColumnType("decimal(11, 7)");

            entity.Property(e => e.LOVID)
                .HasMaxLength(31)
                .IsUnicode(false);

            entity.Property(e => e.QCID)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.TYPEID)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.VALUE).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.QC)
                .WithMany(p => p.TQCDETAIL)
                .HasForeignKey(d => d.QCID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TQCDETAIL_TQC");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<TQCDETAIL> entity);
    }
}
