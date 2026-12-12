using Microsoft.EntityFrameworkCore;
using WellnessHub.Database;
using WellnessHub.Database.Entities;
using WellnessHub.Repositories.Abstractions;

namespace WellnessHub.Repositories.Implementations;

public class AccountRepository(WellnessDbContext db) : IAccountRepository
{
    public Task<Account?> GetByIdAsync(Guid id) =>
        db.Accounts.FirstOrDefaultAsync(a => a.Id == id);

    public Task<Account?> GetByEmailAsync(string normalizedEmail) =>
        db.Accounts.FirstOrDefaultAsync(a => a.Email == normalizedEmail);

    public Task<bool> EmailExistsAsync(string normalizedEmail) =>
        db.Accounts.AnyAsync(a => a.Email == normalizedEmail);

    public async Task AddAsync(Account account)
    {
        db.Accounts.Add(account);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Account account)
    {
        db.Accounts.Update(account);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Account account)
    {
        db.Accounts.Remove(account);
        await db.SaveChangesAsync();
    }
}
