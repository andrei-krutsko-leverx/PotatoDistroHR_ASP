using Npgsql;

namespace PotatoDistroHRM.Services
{
    public interface IDatabaseService
    {
        NpgsqlConnection GetConnection();
    }

    public class DatabaseService : IDatabaseService
    {
        private readonly IConfiguration _configuration;

        public DatabaseService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public NpgsqlConnection GetConnection()
        {
            var connString = _configuration.GetConnectionString("DefaultConnection");
            return new NpgsqlConnection(connString);
        }
    }
}

