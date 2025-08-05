using CHECKER_MAKER_APP.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;

namespace CHECKER_MAKER_APP.DbEngine
{
    public class DBEngine : DbContext 
    {
        public DBEngine(DbContextOptions<DBEngine>   options) : base(options)
        {
           
        }
        public DbSet<Logins> Logins { get; set; }

        public DbSet<Login_Details> Login_Details { get; set; }

        public DbSet<Maker> Maker { get; set; }

        public DbSet<MakerInfo> MakerInfo { get; set; }
    }
}
