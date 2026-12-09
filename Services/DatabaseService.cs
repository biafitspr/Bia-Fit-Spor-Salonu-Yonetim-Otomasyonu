
using BiaFit.Data;
using BiaFit.Models;
using MySqlConnector;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BiaFit.Services
{
    public sealed class DatabaseService
    {
        private readonly DatabaseConnection _databaseConnection;

        public DatabaseService(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection
                ?? throw new ArgumentNullException(nameof(databaseConnection));
        }

        public async Task<ConnectionStatusModel> TestConnectionAsync(
            CancellationToken cancellationToken = default)
        {
            try
            {
                await using MySqlConnection connection =
                    _databaseConnection.BaglantiOlustur();

                await connection.OpenAsync(cancellationToken);

                await using MySqlCommand command = new MySqlCommand(
                    "SELECT DATABASE();",
                    connection
                );

                string databaseName = Convert.ToString(
                    await command.ExecuteScalarAsync(cancellationToken)
                ) ?? "";

                return new ConnectionStatusModel
                {
                    IsConnected = true,
                    Message = "Veritabanı bağlantısı başarılı: " + databaseName
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                return new ConnectionStatusModel
                {
                    IsConnected = false,
                    Message = "Veritabanı bağlantı hatası: " + ex.Message
                };
            }
        }
    }
}
