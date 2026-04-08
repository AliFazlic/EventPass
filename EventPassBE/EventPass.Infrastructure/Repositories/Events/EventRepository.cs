using EventPass.Domain.Entities.Events;
using EventPass.Domain.Interfaces;
using EventPass.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EventPass.Infrastructure.Repositories.Events
{
    public class EventRepository : IEventRepository
    {
        private readonly EventPassDbContext _context;
        private readonly ILogger<EventRepository> _logger;

        public EventRepository(EventPassDbContext context, ILogger<EventRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Event> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Events
                .Include(e => e.Performer)
                .Include(e => e.Category)
                .Include(e => e.Organizer)
                .Include(e => e.Sponsors)
                .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<Event>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Events
                .Include(e => e.Performer)
                .Include(e => e.Category)
                .Include(e => e.Organizer)
                .Include(e => e.Sponsors)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Event>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _context.Events
                .Include(e => e.Performer)
                .Include(e => e.Category)
                .Include(e => e.Organizer)
                .Include(e => e.Sponsors)
                .Where(e => e.Name.Contains(name))
                .ToListAsync(cancellationToken);
        }

        public async Task<Event> AddAsync(Event @event, CancellationToken cancellationToken = default)
        {
            _context.Events.Add(@event);
            await _context.SaveChangesAsync(cancellationToken);
            return @event;
        }

        public async Task<Event> UpdateAsync(Event @event, CancellationToken cancellationToken = default)
        {
            _context.Events.Update(@event);
            await _context.SaveChangesAsync(cancellationToken);
            return @event;
        }

        public async Task DeleteAsync(Event @event, CancellationToken cancellationToken = default)
        {
            _context.Events.Remove(@event);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<(IEnumerable<Event> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            if (pageNumber < 1)
                pageNumber = 1;

            if (pageSize <= 0)
                pageSize = 10;

            var query = _context.Events
                .Include(e => e.Performer)
                .Include(e => e.Category)
                .Include(e => e.Organizer)
                .Include(e => e.Venue)
                .AsQueryable();

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(e => e.StartDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<IEnumerable<Event>> FullTextSearchAsync(string searchTerm, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("Repository full-text search started for term length: {Length}.", searchTerm?.Length ?? 0);

            try
            {
                var sql = @"
                SELECT TOP 50 e.*, KEY_TBL. RANK as SearchRank
                FROM Events e
                INNER JOIN FREETEXTTABLE(Events, (Name, Description), {0}) AS KEY_TBL
                    ON e.Id = KEY_TBL.[KEY]
                ORDER BY KEY_TBL.RANK DESC";

                var events = await _context.Events
                    .FromSqlRaw(sql, searchTerm)
                    .AsNoTracking()
                    .Include(e => e.Performer)
                    .Include(e => e.Category)
                    .Include(e => e.Organizer)
                    .ToListAsync(cancellationToken);

                _logger.LogInformation("Repository full-text search returned {Count} events.", events.Count);
                return events;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository full-text search failed.");
                throw;
            }
        }
    }
}
