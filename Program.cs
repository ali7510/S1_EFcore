using S1_EFcore.DatabaseContext;

namespace S1_EFcore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Add-Migration -Name "InitialCreate" -Context "ITIContext" -OutputDir "MigrationsITI"
            // Update-Database -Context "ITIContext"
            using ITIContext context = new ITIContext();

            // Add-Migration -Name "InitialCreate" -Context "AirlineContext" -OutputDir "MigrationsAL"
            // Update-Database -Context "AirlineContext"
            using AirlineContext airlineContext = new AirlineContext();

        }
    }
}
