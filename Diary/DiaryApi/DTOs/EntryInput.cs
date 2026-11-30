using System.ComponentModel.DataAnnotations;

namespace DiaryApi.DTOs;

public sealed class EntryInput
{
    private string? _title;
    private string? _content;

    [Required(ErrorMessage = "Введите заголовок.")]
    [StringLength(120, ErrorMessage = "В заголовке должно быть не больше 120 символов.")]
    public string? Title
    {
        get => _title;
        init => _title = value?.Trim();
    }

    [Required(ErrorMessage = "Введите текст записи.")]
    [StringLength(10000, ErrorMessage = "В тексте должно быть не больше 10 000 символов.")]
    public string? Content
    {
        get => _content;
        init => _content = value?.Trim();
    }
}
