using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using DiaryApi.DTOs;
using DiaryApi.Models;
using DiaryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace DiaryApi.Controllers;

[ApiController]
[Authorize(Policy = "DiaryUser")]
[Route("api/entries")]
public sealed class EntriesController(IDiaryService service) : ControllerBase
{
    private int OwnerId => int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

    [HttpGet]
    public Task<List<DiaryEntry>> GetAll() => service.GetAllAsync(OwnerId);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DiaryEntry>> GetById(int id) =>
        await service.GetByIdAsync(OwnerId, id) is { } entry ? Ok(entry) : NotFound();

    [HttpPost]
    public async Task<ActionResult<DiaryEntry>> Create(EntryInput input)
    {
        var entry = await service.CreateAsync(OwnerId, input);
        return CreatedAtAction(nameof(GetById), new { id = entry.Id }, entry);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DiaryEntry>> Update(int id, EntryInput input) =>
        await service.UpdateAsync(OwnerId, id, input) is { } entry ? Ok(entry) : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await service.DeleteAsync(OwnerId, id) ? NoContent() : NotFound();
}
