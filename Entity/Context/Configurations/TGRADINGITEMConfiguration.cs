using iPalmsAccess.Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iPalmsAccess.Entity.Context.Configurations
{
    public partial class TGRADINGITEMConfiguration : IEntityTypeConfiguration<TGRADINGITEM>
    {
        public void Configure(EntityTypeBuilder<TGRADINGITEM> entity)
        {
            entity.HasKey(e => new { e.PRODQLYID, e.QLYCATID });

            entity.Property(e => e.PRODQLYID)
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(e => e.QLYCATID)
                  .IsRequired();

            entity.Property(e => e.VALUE)
                  .HasColumnType("decimal(18,4)")
                  .IsRequired();

            // Relasi ke TGRADING
            entity.HasOne(d => d.TGRADING)
                  .WithMany(p => p.TGRADINGITEMS)
                  .HasForeignKey(d => d.PRODQLYID)
                  .HasConstraintName("FK_TGRADINGITEM_TGRADING")
                  .OnDelete(DeleteBehavior.Restrict);

            // Relasi ke MGRADINGQUALITY
            entity.HasOne(d => d.MGRADINGQUALITY)
                  .WithMany(p => p.TGRADINGITEMS)
                  .HasForeignKey(d => d.QLYCATID)
                  .HasConstraintName("FK_TGRADINGITEM_MGRADINGQUALITY")
                  .OnDelete(DeleteBehavior.Restrict);

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<TGRADINGITEM> entity);
    }
}
