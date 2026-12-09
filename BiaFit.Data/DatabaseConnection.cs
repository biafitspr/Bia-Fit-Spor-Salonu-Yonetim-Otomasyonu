
using MySqlConnector;
using System.Threading;
using System.Threading.Tasks;

namespace BiaFit.Data
{
    public sealed class DatabaseConnection
    {
        private readonly string _connectionString =
            "Server=localhost;Port=3306;Database=biafit_db;User ID=root;Password=;";

        public MySqlConnection BaglantiOlustur()
        {
            return new MySqlConnection(_connectionString);
        }

        public async Task<(bool Success, string Message)> TestConnectionAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                await using var connection = BaglantiOlustur();

                await connection.OpenAsync(cancellationToken);

                return (true, "biafit_db bağlantısı başarılı.");
            }
            catch (System.Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
