using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace iPalmsAccess.Entity.Audit.Context
{
    public partial class AuditContext
    {

        private string _connectionString;
        public string ConnectionString { get { return _connectionString; } }

        public AuditContext(DbContextOptions<AuditContext> options)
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



        public void SaveAuditTrail(string by, string to, string note, DateTime date)
        {
            try
            {
                this.Database.ExecuteSqlRawAsync(
                   "EXEC sp_Audit_Insert @By, @To, @DateTime, @Note",
                   new SqlParameter("@By", by),
                   new SqlParameter("@To", to),
                   new SqlParameter("@DateTime", date),
                   new SqlParameter("@Note", note)
                );
                //#if DEBUG
                //                Console.WriteLine($"[{date.ToString("yyyy-MM-dd HH:mm:ss")}]{note}");
                //#endif
            }
            catch (Exception ex)
            { }
        }

        public void SaveAuditTrail(string by, string to, string note)
        {
            SaveAuditTrail(by, to, note, DateTime.Now);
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




    //public class AuditContextHO : AuditContext
    //{
    //    public AuditContextHO(DbContextOptions<AuditContextHO> options) : base(options)
    //    {

    //    }
    //}

    //public class AuditContextEstate : AuditContext
    //{
    //    public AuditContextEstate(DbContextOptions<AuditContextEstate> options) : base(options)
    //    {

    //    }
    //}

}
