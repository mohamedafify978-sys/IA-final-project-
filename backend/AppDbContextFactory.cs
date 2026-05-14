    using global::Eventra.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;
   
namespace Eventra
{


        public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
        {
            public AppDbContext CreateDbContext(string[] args)
            {
                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
                optionsBuilder.UseSqlServer(
                    "Server=LAPTOP-LKKB72MG\\MSSQLSERVER01;Database=Eventra;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"
                );
      

            return new AppDbContext(optionsBuilder.Options);
            }
        }
    
}
