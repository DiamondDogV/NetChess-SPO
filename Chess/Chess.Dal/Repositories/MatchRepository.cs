using Chess.Dal.Interfaces;
using Chess.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chess.Dal.Repositories
{
    public class MatchRepository : IMatchRepository
    {
        private readonly IDbContextFactory<ApplicationDBContext> _factory;
        public MatchRepository(IDbContextFactory<ApplicationDBContext> factory) => _factory = factory;

        private ApplicationDBContext Ctx() => _factory.CreateDbContext();

        public async Task<bool> Create(Match entity)
        {
            await using var db = Ctx();
            await db.Matches.AddAsync(entity);
            return await db.SaveChangesAsync() > 0;
        }

        public async Task<bool> Delete(Match entity)
        {
            await using var db = Ctx();
            db.Matches.Remove(entity);
            return await db.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Match>> SelectAll()
        {
            await using var db = Ctx();
            return await db.Matches.AsNoTracking().ToListAsync();
        }

        public async Task<Match?> SelectById(long id)
        {
            await using var db = Ctx();
            return await db.Matches.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> Update(Match entity)
        {
            await using var db = Ctx();
            db.Matches.Update(entity);
            return await db.SaveChangesAsync() > 0;
        }
    }
}