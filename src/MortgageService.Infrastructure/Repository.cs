using Microsoft.EntityFrameworkCore;
using MortgageService.Application;
using MortgageService.Domain.Entities;

namespace MortgageService.Infrastructure;

public class EfMortgageRepository : IMortgageRepository
{
    private readonly MortgageDbContext _db;
    public EfMortgageRepository(MortgageDbContext db) => _db = db;

    public async Task<Guid> AddAsync(MortgageApplication app, CancellationToken ct)
    {
        _db.Applications.Add(app);
        await _db.SaveChangesAsync(ct);
        return app.Id;
    }

    public Task<MortgageApplication?> GetAsync(Guid id, CancellationToken ct)
        => _db.Applications.FirstOrDefaultAsync(x => x.Id == id, ct);
}
