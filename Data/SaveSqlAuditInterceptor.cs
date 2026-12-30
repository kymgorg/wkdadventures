using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;
using System.Security.Claims;
using wkdaventures_mirror.Services;

namespace wkdadventures_mirror.Data;

public class SaveSqlAuditInterceptor : DbCommandInterceptor
{
    private readonly ILogger _auditLogger;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private readonly UserContextService _userContext;

    public override ValueTask<DbDataReader> ReaderExecutedAsync(
    DbCommand command,
    CommandExecutedEventData eventData,
    DbDataReader result,
    CancellationToken cancellationToken = default)
    {
        LogIfSaveChanges(command, eventData);
        return base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }

    public override DbDataReader ReaderExecuted(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result)
    {
        LogIfSaveChanges(command, eventData);
        return base.ReaderExecuted(command, eventData, result);
    }


    public SaveSqlAuditInterceptor(
        ILoggerFactory loggerFactory,
        UserContextService userContext,
        IHttpContextAccessor httpContextAccessor)
    {
        _auditLogger = loggerFactory.CreateLogger("Audit");
        _httpContextAccessor = httpContextAccessor;
        _userContext = userContext; 
    }

    public override ValueTask<int> NonQueryExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        LogIfSaveChanges(command, eventData);
        return base.NonQueryExecutedAsync(command, eventData, result, cancellationToken);
    }

    public override int NonQueryExecuted(
        DbCommand command,
        CommandExecutedEventData eventData,
        int result)
    {
        LogIfSaveChanges(command, eventData);
        return base.NonQueryExecuted(command, eventData, result);
    }

    private static readonly string[] SensitiveKeywords =
    ["password", "hash", "salt", "secret", "token"];

    private void LogIfSaveChanges(DbCommand command, CommandExecutedEventData eventData)
    {
        if (eventData.CommandSource != CommandSource.SaveChanges)
        {
            return;
        }

        if (command.CommandText.Contains("AppLogs", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var adminEmail = _userContext.CurrentEmail ?? "unknown";
        var parameters = FormatParameters(command.Parameters);

        _auditLogger.LogInformation(
            "SQL executed by {admin_email}: {SqlText} | Params: {SqlParameters}",
            adminEmail,
            command.CommandText.Trim(),
            parameters);
    }

    private static string FormatParameters(DbParameterCollection parameters)
    {
        if (parameters.Count == 0)
        {
            return "(none)";
        }

        var items = new List<string>(parameters.Count);

        foreach (DbParameter param in parameters)
        {
            var isSensitive = SensitiveKeywords.Any(k =>
                param.ParameterName.Contains(k, StringComparison.OrdinalIgnoreCase));

            var formattedValue = isSensitive
                ? "'***'"
                : param.Value is null || param.Value is DBNull
                    ? "NULL"
                    : $"'{param.Value}'";

            items.Add($"{param.ParameterName}={formattedValue}");
        }

        return string.Join(", ", items);
    }
}
