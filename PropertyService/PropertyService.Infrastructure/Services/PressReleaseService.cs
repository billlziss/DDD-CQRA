using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PropertyService.Domain.Interfaces;
using PropertyService.Infrastructure.Context;

namespace PropertyService.Infrastructure.Services;

/// <summary>
/// Implementation of press release service using raw SQL queries.
/// </summary>
public class PressReleaseService : IPressReleaseService
{
    private readonly PropertyServiceDbContext _context;
    private readonly ILogger<PressReleaseService> _logger;

    public PressReleaseService(
        PropertyServiceDbContext context,
        ILogger<PressReleaseService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PressReleaseInfo?> GetPressReleaseInfoAsync(int propertyId, CancellationToken ct = default)
    {
        try
        {
            var connection = _context.Database.GetDbConnection();
            await connection.OpenAsync(ct);
            try
            {
                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT 
                        IsPressReleaseFile,
                        PressReleaseFile,
                        PressReleaseLink
                    FROM PropertyPressRelease
                    WHERE PropertyId = @PropertyId";
                command.Parameters.Add(new SqlParameter("@PropertyId", propertyId));

                using var reader = await command.ExecuteReaderAsync(ct);
                if (await reader.ReadAsync(ct))
                {
                    return new PressReleaseInfo
                    {
                        IsPressReleaseFile = reader.GetInt32(reader.GetOrdinal("IsPressReleaseFile")),
                        PressReleaseFile = reader.IsDBNull(reader.GetOrdinal("PressReleaseFile")) 
                            ? null 
                            : reader.GetString(reader.GetOrdinal("PressReleaseFile")),
                        PressReleaseLink = reader.IsDBNull(reader.GetOrdinal("PressReleaseLink")) 
                            ? null 
                            : reader.GetString(reader.GetOrdinal("PressReleaseLink"))
                    };
                }
            }
            finally
            {
                await connection.CloseAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting press release info for PropertyId={PropertyId}", propertyId);
            throw;
        }

        return null;
    }

    public async Task AddPressReleaseHistoryAsync(
        int propertyId,
        int userId,
        string fileName,
        string ipAddress,
        int configurationId,
        CancellationToken ct = default)
    {
        try
        {
            var insertQuery = @"
                INSERT INTO PressreleaseHistory 
                    (PropertyId, UserId, FileName, IP, CreateDate, ConfigurationId)
                VALUES 
                    ({0}, {1}, {2}, {3}, {4}, {5})";

            await _context.Database.ExecuteSqlRawAsync(
                insertQuery,
                propertyId,
                userId,
                fileName,
                ipAddress,
                DateTime.UtcNow,
                configurationId,
                ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Error adding press release history: PropertyId={PropertyId}, UserId={UserId}", 
                propertyId, 
                userId);
            throw;
        }
    }
}

