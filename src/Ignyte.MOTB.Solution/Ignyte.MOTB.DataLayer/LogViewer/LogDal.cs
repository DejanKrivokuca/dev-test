using Ignyte.MOTB.DataAccess.LogViewer;
using Ignyte.MOTB.DataAccess.LogViewer.Query;
using Ignyte.MOTB.DataLayer.LogViewer.Entities;
using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataLayer.LogViewer;

public class LogDal(MotbLogDbContext db) : ILogDal
{
    public List<LogDTO> FetchPaged(LogListQueryPageObject query)
    {
        var q = ApplyFilters(db.Logs, query);
        q = ApplySorting(q, query);

        return q
            .Skip(query.Skip)
            .Take(query.Take ?? 10)
            .Select(e => MapToDto(e))
            .ToList();
    }

    public int FetchPagedTotalCount(LogListQueryPageObject query)
    {
        return ApplyFilters(db.Logs, query).Count();
    }

    private static IQueryable<LogEntry> ApplyFilters(IQueryable<LogEntry> q, LogListQueryPageObject query)
    {
        if (!string.IsNullOrWhiteSpace(query.MessageSearchTerm))
            q = q.Where(e => e.Message != null && e.Message.Contains(query.MessageSearchTerm));

        if (!string.IsNullOrWhiteSpace(query.LevelSearchTerm))
            q = q.Where(e => e.Level == query.LevelSearchTerm);

        if (!string.IsNullOrWhiteSpace(query.UserIdSearchTerm))
            q = q.Where(e => e.UserId != null && e.UserId.Contains(query.UserIdSearchTerm));

        if (query.FromDate.HasValue)
            q = q.Where(e => e.TimeStamp >= query.FromDate.Value);

        if (query.ToDate.HasValue)
            q = q.Where(e => e.TimeStamp <= query.ToDate.Value);

        return q;
    }

    private static IQueryable<LogEntry> ApplySorting(IQueryable<LogEntry> q, LogListQueryPageObject query)
    {
        var descending = query.SortDirection == SortDirection.Descending;

        return query.SortBy switch
        {
            "Level" => descending ? q.OrderByDescending(e => e.Level) : q.OrderBy(e => e.Level),
            "Message" => descending ? q.OrderByDescending(e => e.Message) : q.OrderBy(e => e.Message),
            "UserId" => descending ? q.OrderByDescending(e => e.UserId) : q.OrderBy(e => e.UserId),
            _ => descending ? q.OrderByDescending(e => e.TimeStamp) : q.OrderBy(e => e.TimeStamp),
        };
    }

    private static LogDTO MapToDto(LogEntry e) => new()
    {
        Id = e.Id,
        Message = e.Message ?? string.Empty,
        MessageTemplate = e.MessageTemplate,
        Level = e.Level ?? string.Empty,
        TimeStamp = e.TimeStamp,
        Exception = e.Exception,
        Properties = e.Properties,
        UserId = e.UserId,
    };
}
