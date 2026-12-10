using DiaryApi.Data;
using DiaryApi.DTOs;
using DiaryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DiaryApi.Services;

public sealed class DiaryService(AppDbContext db) : IDiaryService
{
    private IQueryable<DiaryEntry> EntriesFor(int ownerId) =>
        db.Entries.Where(entry => entry.OwnerId == ownerId);

    public Task<List<DiaryEntry>> GetAllAsync(int ownerId) =>
        EntriesFor(ownerId).AsNoTracking().OrderByDescending(entry => entry.Id).ToListAsync();

    public Task<DiaryEntry?> GetByIdAsync(int ownerId, int id) =>
        EntriesFor(ownerId).AsNoTracking().SingleOrDefaultAsync(entry => entry.Id == id);

    public async Task<DiaryEntry> CreateAsync(int ownerId, EntryInput input)
    {
        var entry = new DiaryEntry
        {
            OwnerId = ownerId,
            Title = input.Title!,
            Content = input.Content!,
            CreatedAt = DateTime.UtcNow
        };
        db.Entries.Add(entry);
        await db.SaveChangesAsync();
        return entry;
    }

    public async Task<DiaryEntry?> UpdateAsync(int ownerId, int id, EntryInput input)
    {
        var updated = await EntriesFor(ownerId).Where(entry => entry.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(entry => entry.Title, input.Title!)
                .SetProperty(entry => entry.Content, input.Content!));
        return updated == 0 ? null : await GetByIdAsync(ownerId, id);
    }

    public async Task<bool> DeleteAsync(int ownerId, int id) =>
        await EntriesFor(ownerId).Where(entry => entry.Id == id).ExecuteDeleteAsync() > 0;
}
