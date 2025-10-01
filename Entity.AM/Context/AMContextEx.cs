using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Entity.AM.Context
{
    public partial class AMContext
    {
        private string _connectionString;
        public string ConnectionString { get { return _connectionString; } }

        public AMContext(DbContextOptions<AMContext> options)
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

    //public class AMContextHO : AMContext
    //{
    //    public AMContextHO(DbContextOptions<AMContextHO> options) : base(options)
    //    {

    //    }
    //}

    //public class AMContextEstate : AMContext
    //{
    //    public AMContextEstate(DbContextOptions<AMContextEstate> options) : base(options)
    //    {

    //    }
    //}

}