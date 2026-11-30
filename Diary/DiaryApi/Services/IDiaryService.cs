using DiaryApi.DTOs;
using DiaryApi.Models;

namespace DiaryApi.Services;

public interface IDiaryService
{
    Task<List<DiaryEntry>> GetAllAsync();
    Task<DiaryEntry?> GetByIdAsync(int id);
    Task<DiaryEntry> CreateAsync(EntryInput input);
    Task<DiaryEntry?> UpdateAsync(int id, EntryInput input);
    Task<bool> DeleteAsync(int id);
}
