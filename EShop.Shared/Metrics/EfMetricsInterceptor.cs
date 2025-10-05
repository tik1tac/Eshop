using System.Data.Common;
using System.Diagnostics;

using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EShop.Shared.Metrics;

public class EfMetricsInterceptor : DbCommandInterceptor
{
    public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        var sw = Stopwatch.StartNew();
        var res = await base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
        sw.Stop();

        MetricRegistory.DbQueryDuration
            .WithLabels("QUERY", command.CommandText.Split(' ').FirstOrDefault() ?? "unknown")
            .Observe(sw.Elapsed.TotalSeconds);

        return res;
    }
}
