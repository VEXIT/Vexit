using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Xunit;
using Vexit.Security.Utils;

namespace Vexit.Tests.Security.Utils;

public class EncryptionUtilTests
{
    private readonly string _encryptionKey;
    private const string JWT_TOKEN = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ.SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c";
    private const string DB_CONNECTION = "Host=localhost;Database=myapp;Username=myuser;Password=mypass123";
    private const string BREVO_API_KEY = "xkeysib-0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcd-efghijklmn";
    private const string STRIPE_API_KEY = "sk_test_51ABC123DEF456GHI789JKLMNOpqrstuvwxyz0123456789abcdefghijklmn";
    private const string BRAINTREE_API_KEY = "access_token$sandbox$0123456789abcdef$01234567890abcdef0123456789abcdef";
    private const string USER_EMAIL = "john.doe@example.com";
    private const string USER_PHONE = "+1-555-123-4567";
    private const string USER_ADDRESS = "123 Main St, Apt 4B, New York, NY 10001";

    public EncryptionUtilTests()
    {
        _encryptionKey = EncryptionUtil.GenKey();
    }

    [Fact]
    public void GenKey_ShouldGenerateValidBase64String()
    {
        // Act
        var key = EncryptionUtil.GenKey();

        // Assert
        Assert.Matches(new Regex(@"^[a-zA-Z0-9+/]*={0,2}$"), key); // Base64 pattern
        Assert.True(key.Length > 0);
    }

    [Theory]
    [InlineData(JWT_TOKEN)]
    [InlineData(DB_CONNECTION)]
    [InlineData(BREVO_API_KEY)]
    [InlineData(STRIPE_API_KEY)]
    [InlineData(BRAINTREE_API_KEY)]
    [InlineData(USER_EMAIL)]
    [InlineData(USER_PHONE)]
    [InlineData(USER_ADDRESS)]
    public void EncryptDecrypt_ShouldReturnOriginalValue(string input)
    {
        // Act
        var encrypted = EncryptionUtil.Encrypt(input, _encryptionKey);
        var decrypted = EncryptionUtil.Decrypt(encrypted, _encryptionKey);

        // Assert
        Assert.NotEqual(input, encrypted); // Encrypted should be different from input
        Assert.Equal(input, decrypted);    // Decrypted should match input
    }

    [Fact]
    public void Encrypt_ShouldProduceDifferentOutputsForSameInput()
    {
        // Arrange
        var input = USER_EMAIL;

        // Act
        var encrypted1 = EncryptionUtil.Encrypt(input, _encryptionKey);
        var encrypted2 = EncryptionUtil.Encrypt(input, _encryptionKey);

        // Assert
        Assert.NotEqual(encrypted1, encrypted2); // Due to random nonce
    }

    [Fact]
    public void Decrypt_ShouldFailWithWrongKey()
    {
        // Arrange
        var wrongKey = EncryptionUtil.GenKey();
        var encrypted = EncryptionUtil.Encrypt(USER_EMAIL, _encryptionKey);

        // Act & Assert
        Assert.Throws<AuthenticationTagMismatchException>(() => 
            EncryptionUtil.Decrypt(encrypted, wrongKey));
    }

    [Fact]
    public void Decrypt_ShouldFailWithTamperedData()
    {
        // Arrange
        var encrypted = EncryptionUtil.Encrypt(USER_EMAIL, _encryptionKey);
        var tampered = encrypted[..^1] + "A"; // Change last character

        // Act & Assert
        Assert.Throws<AuthenticationTagMismatchException>(() => 
            EncryptionUtil.Decrypt(tampered, _encryptionKey));
    }
}