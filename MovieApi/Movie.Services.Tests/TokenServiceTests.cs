using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Movie.Core.DomainContracts;
using Movie.Core.Rules;
using Movie.Services.Security;

namespace Movie.Services.Tests;

public class TokenServiceTests
{
    private static readonly UserAccount Admin = new("user-1", "admin@example.com", "Admin User", [RoleNames.Admin]);

    private static JwtSettings CreateSettings() => new()
    {
        Key = "only-for-unit-tests-0123456789-abcdef",
        Issuer = "TestIssuer",
        Audience = "TestAudience",
        ExpiresInMinutes = 30
    };

    // Kontrollerar en token på samma sätt som API:t gör.
    private static ClaimsPrincipal Validate(string token, JwtSettings settings) =>
        new JwtSecurityTokenHandler().ValidateToken(token, new TokenValidationParameters
        {
            ValidIssuer = settings.Issuer,
            ValidAudience = settings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(settings.KeyBytes)
        }, out _);

    [Fact]
    public void CreateToken_ValidUser_ContainsNameIdAndRole()
    {
        var settings = CreateSettings();

        var result = new TokenService(settings, TimeProvider.System).CreateToken(Admin);

        var principal = Validate(result.Token, settings);
        Assert.Equal(Admin.Email, principal.Identity!.Name);
        Assert.Equal(Admin.Id, principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        Assert.True(principal.IsInRole(RoleNames.Admin));
        Assert.False(principal.IsInRole(RoleNames.User));
    }

    [Fact]
    public void CreateToken_ExpiresAfterTheConfiguredTime()
    {
        var now = new DateTimeOffset(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);

        var result = new TokenService(CreateSettings(), new FixedTimeProvider(now)).CreateToken(Admin);

        Assert.Equal(now.UtcDateTime.AddMinutes(30), result.ExpiresAt);
        Assert.Equal(result.ExpiresAt, new JwtSecurityTokenHandler().ReadJwtToken(result.Token).ValidTo);
    }

    [Fact]
    public void CreateToken_CheckedWithAnotherKey_IsRejected()
    {
        var result = new TokenService(CreateSettings(), TimeProvider.System).CreateToken(Admin);
        var otherSettings = CreateSettings();
        otherSettings.Key = "another-key-for-unit-tests-0123456789";

        Assert.ThrowsAny<SecurityTokenException>(() => Validate(result.Token, otherSettings));
    }

    [Fact]
    public void Validate_CompleteSettings_DoesNotThrow()
    {
        CreateSettings().Validate();
    }

    [Theory]
    [InlineData("")]
    [InlineData("too-short")]
    public void Validate_MissingOrShortKey_Throws(string key)
    {
        var settings = CreateSettings();
        settings.Key = key;

        Assert.Throws<InvalidOperationException>(settings.Validate);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
