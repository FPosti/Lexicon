using System.Text;

namespace Movie.Services.Security;

// Inställningarna i avsnittet "Jwt". Key ska ligga i User Secrets och aldrig i Git.
public class JwtSettings
{
    public const string SectionName = "Jwt";

    // HMAC-SHA256 kräver en nyckel på minst 256 bitar.
    private const int MinKeyBytes = 32;

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiresInMinutes { get; set; } = 30;

    public byte[] KeyBytes => Encoding.UTF8.GetBytes(Key);

    // Stoppa appen direkt vid start om något saknas, i stället för vid första inloggningen.
    public void Validate()
    {
        if (KeyBytes.Length < MinKeyBytes)
        {
            throw new InvalidOperationException(
                $"'{SectionName}:Key' is missing or shorter than {MinKeyBytes} bytes. Set it with user secrets, see the README.");
        }

        if (string.IsNullOrWhiteSpace(Issuer) || string.IsNullOrWhiteSpace(Audience))
        {
            throw new InvalidOperationException($"'{SectionName}:Issuer' and '{SectionName}:Audience' must be set.");
        }

        if (ExpiresInMinutes <= 0)
        {
            throw new InvalidOperationException($"'{SectionName}:ExpiresInMinutes' must be greater than 0.");
        }
    }
}
