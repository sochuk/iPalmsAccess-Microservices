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
    public partial class MGRADINGQUALITYConfiguration : IEntityTypeConfiguration<MGRADINGQUALITY>
    {
        public void Configure(EntityTypeBuilder<MGRADINGQUALITY> entity)
        { 
            entity.HasKey(e => e.ID);

            entity.Property(e => e.ID)
                  .IsRequired();

            entity.Property(e => e.GROUPID);

            entity.Property(e => e.NAME)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.PROD)
                  .HasMaxLength(200)
                  .IsRequired();

            entity.Property(e => e.MAXQTY)
                  .HasColumnType("decimal(18,4)");

            entity.Property(e => e.UOM)
                  .HasMaxLength(10)
                  .HasDefaultValue(string.Empty)
                  .IsRequired();

            entity.Property(e => e.ORDER);

            entity.Property(e => e.ACTIVE)
                  .HasDefaultValue(true);

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<MGRADINGQUALITY> entity);
    }
}
