using Microsoft.EntityFrameworkCore;
using iPalmsAccess.Entity.FileStorage.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using File = iPalmsAccess.Entity.FileStorage.Models.File;

namespace iPalmsAccess.Entity.FileStorage.Context
{
    public partial class FileStorageContext
    {
        private string _connectionString;
        public string ConnectionString { get { return _connectionString; } }

        public FileStorageContext(DbContextOptions<FileStorageContext> options)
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

        public long UploadFile(byte[] fileContents, string fileType, string userName)
        {
            File file = new File
            {
                FileContent = fileContents,
                CreatedBy = userName,
                Created = DateTime.Now,
                FileType = fileType
            };
            var entry = this.Entry<File>(file);
            entry.State = Microsoft.EntityFrameworkCore.EntityState.Added;
            this.SaveChanges();
            return entry.Entity.FileID;
        }

        public long UploadFileBase64(string fileContentsBase64, string fileType, string userName)
        {

            File file = new File
            {
                FileContent = Convert.FromBase64String(fileContentsBase64),
                CreatedBy = userName,
                Created = DateTime.Now,
                FileType = fileType
            };
            var entry = this.Entry<File>(file);
            entry.State = Microsoft.EntityFrameworkCore.EntityState.Added;
            this.SaveChanges();
            return entry.Entity.FileID;
        }

        public bool DeleteFile(long fileId, string userName)
        {
            File file = this.File.Find(fileId);
            if (file == null)
                throw new Exception("File not found");
            var entry = this.Entry<File>(file);
            entry.State = Microsoft.EntityFrameworkCore.EntityState.Deleted;
            this.SaveChanges();
            return true;
        }

        public bool DeleteFiles(IEnumerable<long> fileIds, string userName)
        {
            List<File> files = this.File.Where(o => fileIds.Contains(o.FileID)).ToList();
            if (!files.Any())
                throw new Exception("File not found");
            this.File.RemoveRange(files);
            this.SaveChanges();
            return true;
        }

        public File GetFile(long Id)
        {
            File file = this.File.Find(Id);
            if (file == null)
                throw new Exception("File not found");
            return file;
        }

        public FileBase64 GetFileBase64(long Id)
        {
            var file = this.File.Find(Id);
            if (file == null)
                throw new Exception("File not found");

            FileBase64 fileBase64 = new FileBase64 { 
                FileID = file.FileID,
                FileType = file.FileType,
                Created = file.Created,
                CreatedBy = file.CreatedBy,
                UsedBy = file.UsedBy,
                FileContentBase64 = Convert.ToBase64String(file.FileContent)
            };
            return fileBase64;
        }

        public bool UseFile(long Id, string usedBy)
        {
            if (string.IsNullOrWhiteSpace(usedBy))
                throw new Exception("Please specify file usage");

            File file = this.File.Find(Id);
            if (file == null)
                throw new Exception("File not found");
            file.UsedBy = usedBy;
            this.Entry<File>(file).State = EntityState.Modified;
            this.SaveChanges();
            return true;
        }

    }



    //public class FileStorageContextEstate : FileStorageContext
    //{
    //    public FileStorageContextEstate(DbContextOptions<FileStorageContextEstate> options) : base(options)
    //    {

    //    }
    //}

    //public class FileStorageContextHO : FileStorageContext
    //{
    //    public FileStorageContextHO(DbContextOptions<FileStorageContextHO> options) : base(options)
    //    {

    //    }
    //}

}
