/*************************************************************
 * 
 *  Copyright       :   © VEXIT 2021, www.vexit.com  
 *  Author          :   Vex Tatarevic
 *  Description     :   Util for data encryption using AES-GCM
 *  Date Created    :   2019-12-29
 *  Date Updated    :   2024-12-18  - Vex - Updated to use AES-GCM instead of AES-CBC
 *                      2025-06-23  - Vex - Implemented EncryptWithPassword, EncryptWithPasswordAndSalt, DecryptWithPassword, DecryptWithPasswordAndSalt
 *                      2025-10-23  - Vex - Hardened util: PBKDF2 default 300k iterations; added DeriveKeyPbkdf2 and GenerateSalt; switched GenKey to RNG; added key/ciphertext validation; added secure buffer zeroing; marked weak SHA256(password) and GenIV as obsolete; added explanatory comments.
 *  
 ************************************************************/


using System.Security.Cryptography;
using System.Text;

/*
    Glossary (human-friendly explanations)

    - AES: Advanced Encryption Standard. A widely used symmetric block cipher.
    - GCM: Galois/Counter Mode. A mode of operation for AES that provides authentication.
    - AES-GCM: AES in Galois/Counter Mode. An AEAD cipher that provides both confidentiality (encryption)
      and integrity/authenticity (via an authentication tag). Preferred modern choice.

    - AEAD: Authenticated Encryption with Associated Data. Ensures data is encrypted AND any tampering is detected.

    - Nonce (IV): A number used once. With GCM it's 12 bytes. Must be unique per key. We generate a fresh random nonce
      for every encryption call.

    - Tag (Auth Tag): 16-byte authentication tag produced by AES-GCM. Verifies the ciphertext has not been altered.

    - SHA: Secure Hash Algorithm. SHA-256 is a 256-bit hash function used here in HMAC and legacy derivation.
    - HMAC: Hash-based Message Authentication Code. A keyed hash used by PBKDF2 (here with SHA-256).

    - PBKDF2 (HMAC-SHA256): Password-Based Key Derivation Function 2. Slows down brute-force by iterating many times
      and mixing in a salt. Output is used as the AES key.

    - Salt: Non-secret value used with PBKDF2 so that identical passwords derive different keys. In this low-level util,
      callers provide and persist the salt (deterministic like a domain, or random via GenerateSalt()).

    - Base64: Text encoding for binary data. This util exposes string-in/string-out APIs by Base64-encoding binary values.

    - Key sizes: 16 bytes (128-bit) or 32 bytes (256-bit). This util validates decoded key sizes.

    - SHA-256: Cryptographic hash. Here, only used in obsolete convenience methods (unsalted) and in PBKDF2's HMAC.

    - RNG/CSPRNG: (Cryptographically Secure) Random Number Generator. Used to generate nonces, keys, and salts.
    - KDF: Key Derivation Function. Derives strong keys from passwords (e.g., PBKDF2).
*/

namespace Vexit.Security.Utils;

public class EncryptionUtil
{
    /// <summary>
    ///  Defines Size of the encryption key in bits
    /// </summary>
    public enum KeySize
    {
        OneTwentyEight = 128,
        TwoFiftySix = 256
    }


    //----------------------------------------------------------------
    //      Encryption
    //----------------------------------------------------------------
    #region Encryption

    /// <summary>
    /// Derives a 256-bit AES key from password and salt using PBKDF2 (HMAC-SHA256).
    /// </summary>
    /// <param name="password">Password to derive the key from.</param>
    /// <param name="salt">Salt string (caller-provided; can be deterministic like an app domain or random).
    /// Recommended random length ≥ 16 bytes.</param>
    /// <param name="iterations">PBKDF2 iterations. Default 300k. Increase for higher security.</param>
    /// <returns>Base64-encoded 32-byte key suitable for AES-256.</returns>
    private static string DeriveKeyPbkdf2(string password, string salt, int iterations = 300_000)
    {
        var saltBytes = Encoding.UTF8.GetBytes(salt);
        var passwordBytes = Encoding.UTF8.GetBytes(password);
        var keyBytes = Rfc2898DeriveBytes.Pbkdf2(passwordBytes, saltBytes, iterations, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(keyBytes);
    }
    

    /// <summary>
    /// WARNING: This is a simplified key derivation for low-risk scenarios. <br />
    /// It derives a key by hashing the password.
    /// </summary>
    /// <param name="plainText"></param>
    /// <param name="password"></param>
    /// <returns></returns>
    /// <summary>
    /// Encrypts <paramref name="plainText"/> using a key derived as SHA-256(password).
    /// </summary>
    /// <param name="plainText">Plaintext to encrypt.</param>
    /// <param name="password">Password used directly via SHA-256.</param>
    /// <returns>Base64 string of nonce|tag|ciphertext.</returns>
    /// <remarks>
    /// Obsolete: This derivation is unsalted and vulnerable to brute-force. Use
    /// <see cref="EncryptWithPasswordAndSalt(string, string, string, int)"/> instead.
    /// </remarks>
    [Obsolete("Derives key via SHA-256(password). Use EncryptWithPasswordAndSalt with PBKDF2 instead.")]
    public static string EncryptWithPassword(string plainText, string password)
    {
        using var sha256 = SHA256.Create();
        var keyBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        var key = Convert.ToBase64String(keyBytes);

        // Use the existing, powerful Encrypt method
        return Encrypt(plainText, key);
    }

    /// <summary>
    /// Encrypts <paramref name="plainText"/> using a key derived from password+salt via PBKDF2 (HMAC-SHA256).
    /// </summary>
    /// <param name="plainText">Plaintext to encrypt.</param>
    /// <param name="password">Password used for PBKDF2.</param>
    /// <param name="salt">Salt string (deterministic like app domain or random). Caller persists its value.</param>
    /// <param name="iterations">PBKDF2 iterations (default 300k). Increase for stronger security.</param>
    /// <returns>Base64 string of nonce|tag|ciphertext.</returns>
    public static string EncryptWithPasswordAndSalt(string plainText, string password, string salt, int iterations = 300_000)
    {
        // Derive strong key from password+salt with PBKDF2
        var key = DeriveKeyPbkdf2(password, salt, iterations);
        return Encrypt(plainText, key);
    }

    /// <summary>
    /// Encrypts plaintext using AES-GCM (AEAD).<br />
    /// Framing: <c>nonce(12) | tag(16) | ciphertext</c> then Base64-encoded.
    /// </summary>
    /// <param name="plainText">Plaintext to encrypt.</param>
    /// <param name="key">Base64-encoded AES key (16 bytes for AES-128 or 32 bytes for AES-256).</param>
    /// <returns>Base64 string of the framed output.</returns>
    /// <remarks>
    /// Steps:<br />
    /// 1) Decode and validate key length (16/32 bytes).<br />
    /// 2) Generate a fresh random 12-byte nonce.<br />
    /// 3) Encrypt with AES-GCM to produce ciphertext and a 16-byte auth tag.<br />
    /// 4) Concatenate nonce|tag|ciphertext and return as Base64.
    /// </remarks>
    public static string Encrypt(string plainText, string key)
    {
        // AES-GCM encryption
        // - expects Base64 key (16 or 32 bytes when decoded)
        // - frames output as: nonce (12) | tag (16) | ciphertext
        byte[]? keyBytes = null;
        byte[]? nonce = null;
        byte[]? tag = null;
        byte[]? plaintextBytes = null;
        byte[]? ciphertext = null;
        try
        {
            // 1) Decode Base64 key and ensure it is 128-bit or 256-bit
            keyBytes = Convert.FromBase64String(key);
            if (keyBytes.Length != 16 && keyBytes.Length != 32)
                throw new ArgumentException("Key must decode to 128-bit or 256-bit.");

            // 2) Generate a fresh random 12-byte nonce (unique per encryption)
            nonce = new byte[AesGcm.NonceByteSizes.MaxSize]; // 12 bytes
            RandomNumberGenerator.Fill(nonce);

            // 3) Prepare buffers for ciphertext and authentication tag
            tag = new byte[AesGcm.TagByteSizes.MaxSize]; // 16 bytes
            plaintextBytes = Encoding.UTF8.GetBytes(plainText);
            ciphertext = new byte[plaintextBytes.Length];

            // 4) Encrypt with AES-GCM (produces ciphertext and 16-byte auth tag)
            using var aesGcm = new AesGcm(keyBytes, AesGcm.TagByteSizes.MaxSize);
            aesGcm.Encrypt(nonce, plaintextBytes, ciphertext, tag);

            // 5) Frame as nonce|tag|ciphertext and return Base64 encoding
            var result = new byte[nonce.Length + tag.Length + ciphertext.Length];
            Buffer.BlockCopy(nonce, 0, result, 0, nonce.Length);
            Buffer.BlockCopy(tag, 0, result, nonce.Length, tag.Length);
            Buffer.BlockCopy(ciphertext, 0, result, nonce.Length + tag.Length, ciphertext.Length);
            return Convert.ToBase64String(result);
        }
        // Finally: best-effort secure wipe of sensitive buffers to reduce exposure in memory dumps
        finally
        {
            if (keyBytes is not null) CryptographicOperations.ZeroMemory(keyBytes);
            if (nonce is not null) CryptographicOperations.ZeroMemory(nonce);
            if (tag is not null) CryptographicOperations.ZeroMemory(tag);
            if (plaintextBytes is not null) CryptographicOperations.ZeroMemory(plaintextBytes);
            if (ciphertext is not null) CryptographicOperations.ZeroMemory(ciphertext);
        }
    }

    /// <summary>
    /// Encrypts large plaintext using AES-GCM asynchronously.
    /// Use this method for large text encryption to avoid blocking the main thread.
    /// </summary>
    public static async Task<string> EncryptLargeAsync(string plainText, string key)
    {
        return await Task.Run(() => Encrypt(plainText, key));
    }

    #endregion

    //----------------------------------------------------------------
    //      Decryption
    //----------------------------------------------------------------
    #region Decryption

    /// <summary>
    /// Decrypts <paramref name="cipherText"/> using a key derived as SHA-256(password).
    /// </summary>
    /// <param name="cipherText">Base64 string framed as nonce(12) | tag(16) | ciphertext.</param>
    /// <param name="password">Password used directly via SHA-256.</param>
    /// <returns>Decrypted plaintext.</returns>
    /// <remarks>
    /// Obsolete: Unsalted derivation. Use
    /// <see cref="DecryptWithPasswordAndSalt(string, string, string, int)"/> instead.
    /// </remarks>
    [Obsolete("Derives key via SHA-256(password). Use DecryptWithPasswordAndSalt with PBKDF2 instead.")]
    public static string DecryptWithPassword(string cipherText, string password)
    {
        // The key must be derived in the exact same way to decrypt.
        using var sha256 = SHA256.Create();
        var keyBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        var key = Convert.ToBase64String(keyBytes);

        // Use the existing Decrypt method
        return Decrypt(cipherText, key);
    }

    /// <summary>
    /// Decrypts <paramref name="cipherText"/> using a key derived from password+salt via PBKDF2 (HMAC-SHA256).
    /// </summary>
    /// <param name="cipherText">Base64 string framed as nonce(12) | tag(16) | ciphertext.</param>
    /// <param name="password">Password used for PBKDF2.</param>
    /// <param name="salt">Salt string (deterministic like app domain or random). Must match the value used at encryption.</param>
    /// <param name="iterations">PBKDF2 iterations (default 300k). Must match encryption.</param>
    /// <returns>Decrypted plaintext.</returns>
    public static string DecryptWithPasswordAndSalt(string cipherText, string password, string salt, int iterations = 300_000)
    {
        var key = DeriveKeyPbkdf2(password, salt, iterations);
        return Decrypt(cipherText, key);
    }

    /// <summary>
    /// Decrypts ciphertext using AES-GCM (AEAD).<br />
    /// Input framing (Base64): <c>nonce(12) | tag(16) | ciphertext</c>.
    /// </summary>
    /// <param name="cipherText">Base64 string framed as nonce(12) | tag(16) | ciphertext.</param>
    /// <param name="key">Base64-encoded AES key (16 or 32 bytes when decoded).</param>
    /// <returns>Decrypted plaintext.</returns>
    /// <remarks>
    /// Steps:<br />
    /// 1) Decode key and input; validate key length and minimal framing size.<br />
    /// 2) Split input into nonce(12), tag(16), ciphertext.<br />
    /// 3) AES-GCM decrypt; throws on authentication failure (tampering/wrong key).<br />
    /// 4) Return UTF-8 plaintext string.
    /// </remarks>
    public static string Decrypt(string cipherText, string key)
    {
        // AES-GCM decryption
        // - expects input framed as: nonce (12) | tag (16) | ciphertext
        byte[]? allBytes = null;
        byte[]? keyBytes = null;
        byte[]? nonce = null;
        byte[]? tag = null;
        byte[]? cipherBytes = null;
        byte[]? plaintextBytes = null;
        try
        {
            // 1) Decode inputs and validate key length and minimal framing
            allBytes = Convert.FromBase64String(cipherText);
            keyBytes = Convert.FromBase64String(key);
            if (keyBytes.Length != 16 && keyBytes.Length != 32)
                throw new ArgumentException("Key must decode to 128-bit or 256-bit.");

            var nonceLen = AesGcm.NonceByteSizes.MaxSize; // 12
            var tagLen = AesGcm.TagByteSizes.MaxSize;     // 16
            if (allBytes.Length < nonceLen + tagLen)
                throw new ArgumentException("Ciphertext is too short or corrupted.");

            // 2) Split framed input into nonce, tag, and ciphertext slices
            nonce = new byte[nonceLen];
            tag = new byte[tagLen];
            cipherBytes = new byte[allBytes.Length - nonceLen - tagLen];

            Buffer.BlockCopy(allBytes, 0, nonce, 0, nonce.Length);
            Buffer.BlockCopy(allBytes, nonce.Length, tag, 0, tag.Length);
            Buffer.BlockCopy(allBytes, nonce.Length + tag.Length, cipherBytes, 0, cipherBytes.Length);

            // 3) Decrypt and authenticate with AES-GCM (throws if tampered or wrong key)
            plaintextBytes = new byte[cipherBytes.Length];
            using var aesGcm = new AesGcm(keyBytes, AesGcm.TagByteSizes.MaxSize);
            aesGcm.Decrypt(nonce, cipherBytes, tag, plaintextBytes);

            // 4) Convert plaintext bytes back to UTF-8 string
            return Encoding.UTF8.GetString(plaintextBytes);
        }
        // Finally: best-effort secure wipe of sensitive buffers to reduce exposure in memory dumps
        finally
        {
            if (allBytes is not null) CryptographicOperations.ZeroMemory(allBytes);
            if (keyBytes is not null) CryptographicOperations.ZeroMemory(keyBytes);
            if (nonce is not null) CryptographicOperations.ZeroMemory(nonce);
            if (tag is not null) CryptographicOperations.ZeroMemory(tag);
            if (cipherBytes is not null) CryptographicOperations.ZeroMemory(cipherBytes);
            if (plaintextBytes is not null) CryptographicOperations.ZeroMemory(plaintextBytes);
        }
    }

    /// <summary>
    /// Decrypts large ciphertext using AES-GCM asynchronously.
    /// Use this method for large text decryption to avoid blocking the main thread.
    /// </summary>
    public static async Task<string> DecryptLargeAsync(string cipherText, string key)
    {
        return await Task.Run(() => Decrypt(cipherText, key));
    }

    #endregion

    //----------------------------------------------------------------
    //      Key Generation
    //----------------------------------------------------------------
    #region Key-Gen

    /// <summary>
    /// Generate a 256-bit AES key and return as Base64.
    /// </summary>
    public static string GenKey()
    {
        // Rationale: Use a CSPRNG to explicitly produce a raw 32-byte key (AES-256)
        // - Provider-agnostic and avoids cipher defaults (some providers default to 128-bit)
        // - Makes intent clear: generate key bytes, not IV or mode parameters
        //
        // Alternative (.NET AES) for reference:
        // using (var aes = Aes.Create())
        // {
        //     aes.KeySize = 256;       // ensure 256-bit; defaults may differ by provider
        //     aes.GenerateKey();        // generate a random key
        //     return Convert.ToBase64String(aes.Key);
        // }

        // Generate a 256-bit AES key using a CSPRNG
        var key = new byte[32];
        RandomNumberGenerator.Fill(key);
        var keyString = Convert.ToBase64String(key);
        CryptographicOperations.ZeroMemory(key);
        return keyString;
    }

    /// <summary>
    ///  Generates AES Managed IV.
    /// </summary>
    /// <returns></returns>
    [Obsolete("Not required for AES-GCM (nonce is generated internally). Retained for backward compatibility.")]
    public static string GenIV()
    {
        var ivString = "";
        using (var aes = Aes.Create())
        {
            var iv = aes.IV;
            ivString = Convert.ToBase64String(iv);
        }
        return ivString;
    }

    /// <summary>
    /// Generate a random salt for PBKDF2 as Base64.<br />
    /// This util does NOT persist salts; callers must store and reuse the same salt for derivation.
    /// </summary>
    /// <param name="byteCount">Salt size in bytes (default 16; use 16–32 for most cases).</param>
    /// <returns>Base64-encoded salt string.</returns>
    /// <remarks>
    /// Usage guidance:<br />
    /// - Deterministic salt (e.g., your app domain) is acceptable when required by design; pass it directly to PBKDF2 methods.<br />
    /// - Random salt provides better uniqueness; generate once and persist at a higher layer (e.g., alongside ciphertext metadata).<br />
    /// - This low-level util is intentionally stateless: it never stores salts or keys.
    /// </remarks>
    public static string GenerateSalt(int byteCount = 16)
    {
        var salt = new byte[byteCount];
        RandomNumberGenerator.Fill(salt);
        var b64 = Convert.ToBase64String(salt);
        CryptographicOperations.ZeroMemory(salt);
        return b64;
    }

    #endregion
}