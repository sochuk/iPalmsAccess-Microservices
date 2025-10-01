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
    public partial class MGRADINGQUALITYGROUPConfiguration : IEntityTypeConfiguration<MGRADINGQUALITYGROUP>
    {
        public void Configure(EntityTypeBuilder<MGRADINGQUALITYGROUP> entity)
        { 
            entity.HasKey(e => e.GROUPID);

            entity.Property(e => e.GROUPID)
                  .IsRequired();

            entity.Property(e => e.NAME);

            entity.Property(e => e.ORDER);

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<MGRADINGQUALITYGROUP> entity);
    }
}
