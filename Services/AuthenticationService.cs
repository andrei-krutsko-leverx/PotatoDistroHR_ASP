using PotatoDistroHRM.Models;
using Npgsql;

namespace PotatoDistroHRM.Services
{
    public interface IAuthenticationService
    {
        Task<(bool Success, int UserId, string FullName)> AuthenticateAsync(int id, string password, string mode);
    }

    public class AuthenticationService : IAuthenticationService
    {
        private readonly IDatabaseService _databaseService;

        public AuthenticationService(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<(bool Success, int UserId, string FullName)> AuthenticateAsync(int id, string password, string mode)
        {
            try
            {
                using (var conn = _databaseService.GetConnection())
                {
                    await conn.OpenAsync();
                    
                    string query;
                    if (mode == "Employee")
                    {
                        query = "SELECT EMPLOYEE.id, EMPLOYEE.fname, EMPLOYEE.lname FROM EMPLOYEE, ACCOUNT " +
                                "WHERE ACCOUNT.id = @id AND ACCOUNT.password = @password AND EMPLOYEE.id = ACCOUNT.id;";
                    }
                    else if (mode == "Admin")
                    {
                        query = "SELECT EMPLOYEE.id, EMPLOYEE.fname, EMPLOYEE.lname FROM EMPLOYEE, ACCOUNT_ADMIN " +
                                "WHERE ACCOUNT_ADMIN.id = @id AND ACCOUNT_ADMIN.password = @password AND EMPLOYEE.id = ACCOUNT_ADMIN.id;";
                    }
                    else
                    {
                        return (false, 0, "");
                    }

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("id", id);
                        cmd.Parameters.AddWithValue("password", password);

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                var userId = reader.GetInt32(0);
                                var firstName = reader.GetString(1);
                                var lastName = reader.GetString(2);
                                var fullName = $"{firstName} {lastName}";
                                return (true, userId, fullName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Authentication error: {ex.Message}");
            }

            return (false, 0, "");
        }
    }
}

