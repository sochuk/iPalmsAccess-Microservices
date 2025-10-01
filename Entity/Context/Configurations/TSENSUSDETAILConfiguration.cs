using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using iPalmsAccess.Entity.Models;

namespace iPalmsAccess.Entity.Context.Configurations
{
    public partial class TSENSUSDETAILConfiguration : IEntityTypeConfiguration<TSENSUSDETAIL>
    {
        public void Configure(EntityTypeBuilder<TSENSUSDETAIL> entity)
        {
            entity.HasKey(e => new { e.ID, e.LINENO, e.PKKNO });

            entity.Property(e => e.ID)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.SENSUSID)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.LINENO).HasColumnType("int");
            entity.Property(e => e.PKKNO).HasColumnType("int");

            entity.Property(e => e.SENSUSTYPE)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.VALUE).HasColumnType("int");

            entity.Property(e => e.UPLOADEDIMAGE).HasColumnType("datetime");

            entity.Property(e => e.NOTE)
                .HasMaxLength(50)
                .IsUnicode(false);
        }
    }
}
