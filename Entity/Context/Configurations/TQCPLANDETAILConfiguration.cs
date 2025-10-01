using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using iPalmsAccess.Entity.Models;

namespace iPalmsAccess.Entity.Context.Configurations
{
    public partial class TQCPLANDETAILConfiguration : IEntityTypeConfiguration<TQCPLANDETAIL>
    {
        public void Configure(EntityTypeBuilder<TQCPLANDETAIL> entity)
        {

            entity.HasKey(e => new { e.ID });

            entity.Property(e => e.ID)
                .IsUnicode(false);

            entity.Property(e => e.QCPLANID)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.QCTYPEID)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.DIVID)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.BLOCKID)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.QTY).HasColumnType("int");

            entity.HasOne(d => d.QCTYPE)
                .WithMany(p => p.TQCPLANDETAIL)
                .HasForeignKey(d => d.QCTYPEID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TQCPLANDETAIL_MQCTYPE");

            entity.HasOne(d => d.QCPLAN)
                .WithMany(p => p.TQCPLANDETAIL)
                .HasForeignKey(d => d.QCPLANID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TQCPLANDETAIL_TQCPLAN");

            entity.HasOne(d => d.DIV)
                .WithMany(p => p.TQCPLANDETAIL)
                .HasForeignKey(d => d.DIVID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TQCPLANDETAIL_MDIVISI");

            entity.HasOne(d => d.BLOCK)
                .WithMany(p => p.TQCPLANDETAIL)
                .HasForeignKey(d => d.BLOCKID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TQCPLANDETAIL_MBLOCK");

            OnConfigurePartial(entity);
        }
        partial void OnConfigurePartial(EntityTypeBuilder<TQCPLANDETAIL> entity);
    }
}
