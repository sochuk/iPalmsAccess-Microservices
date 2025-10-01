using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using iPalmsAccess.Entity.Models;

namespace iPalmsAccess.Entity.Context.Configurations
{
    public partial class TSENSUSConfiguration : IEntityTypeConfiguration<TSENSUS>
    {
        public void Configure(EntityTypeBuilder<TSENSUS> entity)
        {

            entity.HasKey(e => new { e.ID });

            entity.Property(e => e.ID)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.DATE).HasColumnType("datetime");

            entity.Property(e => e.DIVID)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.BLOCKID)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.CONTIGENCY)
                .IsRequired()
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))");

            entity.Property(e => e.STARTLONG).HasColumnType("decimal(11, 7)");
            entity.Property(e => e.STARTLAT).HasColumnType("decimal(11, 7)");

            entity.Property(e => e.ENDLONG).HasColumnType("decimal(11, 7)");
            entity.Property(e => e.ENDLAT).HasColumnType("decimal(11, 7)");

            entity.Property(e => e.STATUS)
                .HasMaxLength(1)
                .IsUnicode(false);

            entity.Property(e => e.DEVICEID)
                .HasMaxLength(50)
                .IsUnicode(false);


            entity.Property(e => e.CREATEBY)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CREATED).HasColumnType("datetime");

            entity.Property(e => e.UPDATEBY)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UPDATED).HasColumnType("datetime");

            entity.Property(e => e.UPLOADED).HasColumnType("datetime");

            OnConfigurePartial(entity);
        }
        partial void OnConfigurePartial(EntityTypeBuilder<TSENSUS> entity);
    }
}