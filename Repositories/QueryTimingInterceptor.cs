using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace Repositories
{
    public class QueryTimingInterceptor: DbCommandInterceptor
    {
        public override ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result,
        CancellationToken cancellationToken = default)
        {
            Console.WriteLine($"SQL took {eventData.Duration.TotalMilliseconds} ms: {command.CommandText}");
            return base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
        }
    }
}
