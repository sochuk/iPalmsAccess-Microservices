using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using iPalmsAccess.Entity.Models;

namespace iPalmsAccess.Entity.Context.Configurations
{
    public partial class LHDConfiguration : IEntityTypeConfiguration<LHD>
    {
        public void Configure(EntityTypeBuilder<LHD> entity)
        {
            entity.HasKey(e => e.ID);

            entity.Property(e => e.UNITID)
                            .IsRequired()
                            .HasMaxLength(10)
                            .IsUnicode(false);

            entity.Property(e => e.DIVID)
                .IsRequired()
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.Property(e => e.DATE).HasColumnType("datetime");

            entity.Property(e => e.ACTIVITYID)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.ROTATION)
                .IsRequired()
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.Property(e => e.HAHI).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.HAMTD).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.HAYTD).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.HKHI).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.HKMTD).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.HKYTD).HasColumnType("decimal(6, 2)");

            entity.Property(e => e.MATERIALID)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.QTY)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<LHD> entity);
    }
}
