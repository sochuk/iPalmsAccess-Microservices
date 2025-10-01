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
    public partial class TGRADINGConfiguration : IEntityTypeConfiguration<TGRADING>
    {
        public void Configure(EntityTypeBuilder<TGRADING> entity)
        {

            entity.HasKey(e => e.ID);

            entity.Property(e => e.ID)
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(e => e.SPBNO)
                  .HasMaxLength(35)
                  .IsRequired();
            entity.Property(e => e.MILLID)
                  .HasMaxLength(20)
                  .IsRequired();
            entity.Property(e => e.DIVID)
                  .HasMaxLength(20)
                  .IsRequired();
            entity.Property(e => e.DATE)
                  .IsRequired();

            entity.Property(e => e.STATUS)
                  .HasMaxLength(1)
                  .IsRequired();

            entity.Property(e => e.UPDATED)
                  .IsRequired();

            entity.Property(e => e.UPLOADEDIMAGE)
                  .HasColumnType("datetime");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<TGRADING> entity);
    }
}
