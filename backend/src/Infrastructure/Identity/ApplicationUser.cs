using Microsoft.AspNetCore.Identity;

namespace Aqly.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
    public string PreferredLanguage { get; set; } = "en"; // "en" | "ar" — drives first-load locale
    public string PreferredTheme { get; set; } = "light";  // "light" | "dark"

    public string? RefreshTokenHash { get; set; }
    public DateTimeOffset? RefreshTokenExpiresAt { get; set; }
}
