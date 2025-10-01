using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Entity.Context
{
    public partial class PMSContext
    {
        private string _connectionString;
        public string ConnectionString { get { return _connectionString; } }

        public PMSContext(DbContextOptions options)
           : base(options)
        {
            ReadOptions(options);
        }

        private void ReadOptions(DbContextOptions options)
        {
            foreach (var extension in options.Extensions)
            {
                if (extension.GetType() == typeof(Microsoft.EntityFrameworkCore.SqlServer.Infrastructure.Internal.SqlServerOptionsExtension))
                {
                    _connectionString = ((Microsoft.EntityFrameworkCore.SqlServer.Infrastructure.Internal.SqlServerOptionsExtension)extension).ConnectionString;
                    break;
                }
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connectionString, options =>
            {
                options.UseCompatibilityLevel(110); // SQL Server 2016 compatibility
                options.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
            });
        }
    }

    public class PMSContextHO : PMSContext
    {
        public PMSContextHO(DbContextOptions<PMSContextHO> options) : base(options)
        {

        }
    }

    public class PMSContextEstate : PMSContext
    {
        public PMSContextEstate(DbContextOptions<PMSContextEstate> options) : base(options)
        {

        }
    }
}
