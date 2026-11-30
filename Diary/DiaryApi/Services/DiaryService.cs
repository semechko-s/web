using DiaryApi.Data;
using DiaryApi.DTOs;
using DiaryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DiaryApi.Services;

public sealed class DiaryService(AppDbContext db) : IDiaryService
{
    public Task<List<DiaryEntry>> GetAllAsync() =>
        db.Entries.AsNoTracking().OrderByDescending(entry => entry.Id).ToListAsync();

    public Task<DiaryEntry?> GetByIdAsync(int id) =>
        db.Entries.AsNoTracking().SingleOrDefaultAsync(entry => entry.Id == id);

    public async Task<DiaryEntry> CreateAsync(EntryInput input)
    {
        var entry = new DiaryEntry
        {
            Title = input.Title!,
            Content = input.Content!,
            CreatedAt = DateTime.UtcNow
        };
        db.Entries.Add(entry);
        await db.SaveChangesAsync();
        return entry;
    }

    public async Task<DiaryEntry?> UpdateAsync(int id, EntryInput input)
    {
        var updated = await db.Entries.Where(entry => entry.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(entry => entry.Title, input.Title!)
                .SetProperty(entry => entry.Content, input.Content!));
        return updated == 0 ? null : await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id) =>
        await db.Entries.Where(entry => entry.Id == id).ExecuteDeleteAsync() > 0;
}
