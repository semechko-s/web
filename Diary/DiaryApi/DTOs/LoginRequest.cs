using System.ComponentModel.DataAnnotations;

namespace DiaryApi.DTOs;
public record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);
