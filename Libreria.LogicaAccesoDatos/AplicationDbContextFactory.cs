using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Libreria.LogicaAccesoDatos
{
    public class AplicationDbContextFactory : IDesignTimeDbContextFactory<AplicationDBContext>
    {
        public AplicationDBContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AplicationDBContext>();

            // Cambiá esta cadena según tu entorno (Docker en Mac)
            optionsBuilder.UseSqlServer("Server=localhost,1433;Database=Obligatorio;User Id=sa;Password=Sancarlos2730;TrustServerCertificate=True;MultipleActiveResultSets=true");

            return new AplicationDBContext(optionsBuilder.Options);
        }
    }
}