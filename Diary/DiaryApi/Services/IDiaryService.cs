using DiaryApi.DTOs;
using DiaryApi.Models;

namespace DiaryApi.Services;

public interface IDiaryService
{
    Task<List<DiaryEntry>> GetAllAsync(int ownerId);
    Task<DiaryEntry?> GetByIdAsync(int ownerId, int id);
    Task<DiaryEntry> CreateAsync(int ownerId, EntryInput input);
    Task<DiaryEntry?> UpdateAsync(int ownerId, int id, EntryInput input);
    Task<bool> DeleteAsync(int ownerId, int id);
}
