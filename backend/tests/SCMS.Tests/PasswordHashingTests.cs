using BCrypt.Net;
using Xunit;

namespace SCMS.Tests;

public class PasswordHashingTests
{
    [Fact]
    public void HashPassword_ProducesNonPlainTextHash()
    {
        var password = "Admin@12345";
        var hash = BCrypt.Net.BCrypt.HashPassword(password);

        Assert.False(string.IsNullOrWhiteSpace(hash));
        Assert.NotEqual(password, hash);
    }

    [Fact]
    public void VerifyPassword_ReturnsTrueForCorrectPassword()
    {
        var password = "Admin@12345";
        var hash = BCrypt.Net.BCrypt.HashPassword(password);

        Assert.True(BCrypt.Net.BCrypt.Verify(password, hash));
    }

    [Fact]
    public void VerifyPassword_ReturnsFalseForWrongPassword()
    {
        var password = "Admin@12345";
        var hash = BCrypt.Net.BCrypt.HashPassword(password);

        Assert.False(BCrypt.Net.BCrypt.Verify("WrongPassword", hash));
    }
}
