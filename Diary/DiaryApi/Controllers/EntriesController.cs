using DiaryApi.DTOs;
using DiaryApi.Models;
using DiaryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace DiaryApi.Controllers;

[ApiController]
[Route("api/entries")]
public sealed class EntriesController(IDiaryService service) : ControllerBase
{
    [HttpGet]
    public Task<List<DiaryEntry>> GetAll() => service.GetAllAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DiaryEntry>> GetById(int id) =>
        await service.GetByIdAsync(id) is { } entry ? Ok(entry) : NotFound();

    [HttpPost]
    public async Task<ActionResult<DiaryEntry>> Create(EntryInput input)
    {
        var entry = await service.CreateAsync(input);
        return CreatedAtAction(nameof(GetById), new { id = entry.Id }, entry);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DiaryEntry>> Update(int id, EntryInput input) =>
        await service.UpdateAsync(id, input) is { } entry ? Ok(entry) : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await service.DeleteAsync(id) ? NoContent() : NotFound();
}
