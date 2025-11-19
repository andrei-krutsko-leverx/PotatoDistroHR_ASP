using PotatoDistroHRM.Models;
using Npgsql;

namespace PotatoDistroHRM.Services
{
    public interface IDepartmentService
    {
        Task<string> GetDepartmentNameAsync(int deptId);
        Task<string> GetManagerNameAsync(int managerId);
        Task<int> GetManagerIdAsync(string managerName);
    }

    public class DepartmentService : IDepartmentService
    {
        private readonly IDatabaseService _databaseService;
        private const string QUERY_DEPT_NAME = "SELECT name from department where id=@id";
        private const string QUERY_MANAGER_NAME = "SELECT fname, lname from employee where id=@id";
        private const string QUERY_MANAGER_ID = "SELECT id from employee where fname = @fname and lname = @lname";

        public DepartmentService(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<string> GetDepartmentNameAsync(int deptId)
        {
            if (deptId == 0)
                return "";

            try
            {
                using (var conn = _databaseService.GetConnection())
                {
                    await conn.OpenAsync();
                    using (var cmd = new NpgsqlCommand(QUERY_DEPT_NAME, conn))
                    {
                        cmd.Parameters.AddWithValue("id", deptId);
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return reader.GetString(0);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting department name: {ex.Message}");
            }

            return "";
        }

        public async Task<string> GetManagerNameAsync(int managerId)
        {
            if (managerId == 0)
                return "";

            try
            {
                using (var conn = _databaseService.GetConnection())
                {
                    await conn.OpenAsync();
                    using (var cmd = new NpgsqlCommand(QUERY_MANAGER_NAME, conn))
                    {
                        cmd.Parameters.AddWithValue("id", managerId);
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return reader.GetString(0) + " " + reader.GetString(1);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting manager name: {ex.Message}");
            }

            return "";
        }

        public async Task<int> GetManagerIdAsync(string managerName)
        {
            int curPos = managerName.IndexOf(" ");

            while (curPos != -1)
            {
                string fname = managerName.Substring(0, curPos);
                string lname = managerName.Substring(curPos + 1);

                try
                {
                    using (var conn = _databaseService.GetConnection())
                    {
                        await conn.OpenAsync();
                        using (var cmd = new NpgsqlCommand(QUERY_MANAGER_ID, conn))
                        {
                            cmd.Parameters.AddWithValue("fname", fname);
                            cmd.Parameters.AddWithValue("lname", lname);
                            using (var reader = await cmd.ExecuteReaderAsync())
                            {
                                if (await reader.ReadAsync() && !reader.IsDBNull(0))
                                {
                                    return reader.GetInt32(0);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error getting manager id: {ex.Message}");
                }

                curPos = managerName.IndexOf(" ", curPos + 1);
            }

            return 0;
        }
    }
}

