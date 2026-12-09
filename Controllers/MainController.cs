using BiaFit.Models;
using BiaFit.Services;

namespace BiaFit.Controllers;

public sealed class MainController
{
    private readonly DatabaseService _databaseService;

    public MainController(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public Task<ConnectionStatusModel> TestDatabaseConnectionAsync(CancellationToken cancellationToken = default)
    {
        return _databaseService.TestConnectionAsync(cancellationToken);
    }
}
