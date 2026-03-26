/*************************************************************
 * 
 *  Copyright    :  © VEXIT 2025, www.vexit.com  
 *  Author       :  Vex Tatarevic
 *  Date Created :  2025-11-04 - Created ChecksumUtil class for file integrity checks.
 *  Date Updated :
 *  
 ************************************************************/

using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Vexit.Security.Utils;

/// <summary>
/// Provides cryptographic file integrity verification utilities for VEXIT applications.<br />
/// This utility generates and validates SHA-256/SHA-512 checksums with metadata storage<br />
/// for secure file integrity verification, commonly used for key vaults, configuration files,<br />
/// and other critical application assets.
/// </summary>
public static class ChecksumUtil
{

    //------------------------------------------------------
    //      Fields
    //------------------------------------------------------

    public static readonly List<HashAlgorithmName> SupportedHashAlgorithms = new List<HashAlgorithmName> { HashAlgorithmName.SHA256, HashAlgorithmName.SHA512 };
    private static readonly JsonSerializerOptions JsonReadOptions = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly JsonSerializerOptions JsonWriteOptions = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    private record ChecksumMetadata
    {
        public int Version { get; init; }
        /// <summary>
        /// String from System.Security.Cryptography.HashAlgorithmName  : SHA256 | SHA512 <br/>
        /// Example: HashAlgorithmName.SHA256.Name
        /// </summary>
        public string HashAlgo { get; init; } = string.Empty;
        public string FilePath { get; init; } = string.Empty;
        public string FilePathHash { get; init; } = string.Empty;
        public long Size { get; init; }
        public DateTime CreatedUtc { get; init; }
        public string Purpose { get; init; } = string.Empty;
        public string AppVersion { get; init; } = string.Empty;
        public string Digest { get; init; } = string.Empty;
    }

    //------------------------------------------------------
    //      Methods
    //------------------------------------------------------

    /// <summary>
    /// Computes the hash of a file's contents using the specified algorithm (streaming, no memory issues).
    /// </summary>
    /// <param name="filePath">Absolute path to the file.</param>
    /// <param name="algorithm">Hash algorithm to use. Defaults to SHA-256.</param>
    /// <returns>Hex string of the hash.</returns>
    /// <exception cref="FileNotFoundException">If the file doesn't exist.</exception>
    /// <exception cref="IOException">If file access fails.</exception>
    /// <exception cref="NotSupportedException">If the algorithm is not supported.</exception>
    public static string Generate(string filePath, HashAlgorithmName algorithm = default)
    {
        if (algorithm == default) algorithm = HashAlgorithmName.SHA256;

        var algorithmName = algorithm.Name ?? throw new ArgumentException("Algorithm name cannot be null");
        ValidateHashAlgoName(algorithmName);

        using var hashAlgorithm = CreateHashAlgorithm(algorithmName)!;
        // Note: CreateHashAlgorithm returns non-null after validation

        using var stream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 1024 * 128,
            options: FileOptions.SequentialScan);
        var hash = hashAlgorithm.ComputeHash(stream);
        return Convert.ToHexString(hash).ToLower();
    }

    /// <summary>
    /// Generates a checksum for the file and saves it to the VEXIT store.
    /// </summary>
    /// <param name="filePath">Absolute path to the file.</param>
    /// <param name="purpose">Purpose of the checksum (for metadata).</param>
    /// <param name="algorithm">Hash algorithm to use. Defaults to SHA-256.</param>
    /// <returns>The path to the saved checksum file.</returns>
    /// <exception cref="Exception">If saving fails (e.g., disk space, permissions).</exception>
    public static string Save(string filePath, string storeDirPath, string purpose = "file-integrity", HashAlgorithmName algorithm = default)
    {
        if (algorithm == default) algorithm = HashAlgorithmName.SHA256;

        var algorithmName = algorithm.Name ?? throw new ArgumentException("Algorithm name cannot be null");
        ValidateHashAlgoName(algorithmName);

        var hash = Generate(filePath, algorithm);
        var storePath = GetChecksumStorePath(filePath, storeDirPath);
        var normalizedPath = NormalizePath(filePath);
        var filePathHash = ComputeSha256(normalizedPath);
        var fileInfo = new FileInfo(filePath);

        var metadata = new ChecksumMetadata
        {
            Version = 1,
            HashAlgo = algorithmName,  // Validated above
            FilePath = normalizedPath,
            FilePathHash = filePathHash,
            Size = fileInfo.Length,
            CreatedUtc = DateTime.UtcNow,
            Purpose = purpose,
            AppVersion = GetAppVersion(),
            Digest = hash
        };

        var json = JsonSerializer.Serialize(metadata, JsonWriteOptions);
        var dir = Path.GetDirectoryName(storePath);
        if (dir == null)
        {
            throw new InvalidOperationException("Invalid checksum store path: no directory component.");
        }
        Directory.CreateDirectory(dir);

        // Ensure atomic replace within the same directory/volume
        var tempFile = Path.Combine(dir, $"{Path.GetFileName(storePath)}.tmp-{Guid.NewGuid():N}");
        File.WriteAllText(tempFile, json);
        File.Move(tempFile, storePath, overwrite: true);
        return storePath;
    }

    /// <summary>
    /// Verifies a file against its stored checksum.
    /// </summary>
    /// <param name="filePath">Absolute path to the file.</param>
    /// <returns>Tuple: (isValid, reason). If isValid is false, reason explains why.</returns>
    /// <exception cref="FileNotFoundException">If the checksum entry doesn't exist.</exception>
    public static (bool isValid, string? reason) Verify(string filePath, string storeDirPath)
    {
        var storePath = GetChecksumStorePath(filePath, storeDirPath);
        if (!File.Exists(storePath))
            throw new FileNotFoundException("Checksum entry not found", storePath);

        var json = File.ReadAllText(storePath);
        var metadata = JsonSerializer.Deserialize<ChecksumMetadata>(json, JsonReadOptions)!;

        ValidateHashAlgoName(metadata.HashAlgo);

        var algorithm = new HashAlgorithmName(metadata.HashAlgo);

        var fileInfo = new FileInfo(filePath);
        if (fileInfo.Length != metadata.Size)
            return (false, "File size changed");

        var currentHash = Generate(filePath, algorithm);
        if (!string.Equals(currentHash, metadata.Digest, StringComparison.OrdinalIgnoreCase))
            return (false, "Hash mismatch");

        return (true, null);
    }

    /// <summary>
    /// Gets the deterministic path for a checksum entry in the VEXIT store.
    /// </summary>
    /// <param name="originalFilePath">Absolute path to the original file.</param>
    /// <param name="storeDirPath">Absolute path to the store directory.</param>
    /// <returns>Absolute path to the checksum file in the store directory.</returns>
    public static string GetChecksumStorePath(string originalFilePath, string storeDirPath)
    {
        var normalized = NormalizePath(originalFilePath);
        var filePathHash = ComputeSha256(normalized);
        var shard1 = filePathHash.Substring(0, 2);
        var shard2 = filePathHash.Substring(2, 2);
        return Path.Combine(storeDirPath, shard1, shard2, $"{filePathHash}.sha");
    }


    //------------------------------------------------------
    //      Private Methods
    //------------------------------------------------------
    private static void ValidateHashAlgoName(string? name)
    {
        var supportedAlgosStrings = SupportedHashAlgorithms.Select(alg => alg.Name).ToList();
        if (string.IsNullOrEmpty(name) || !supportedAlgosStrings.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"Hash algorithm '{name}' is not supported.");
        }
    }

    private static string GetAppVersion()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var version = assembly.GetName().Version;
        var productName = assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? assembly.GetName().Name;
        return $"{productName}/{version}";
    }

    private static HashAlgorithm? CreateHashAlgorithm(string algorithmName)
    {
        return algorithmName switch
        {
            "SHA256" => SHA256.Create(),
            "SHA512" => SHA512.Create(),
            _ => null
        };
    }

    private static string NormalizePath(string path)
    {
        var fullPath = Path.GetFullPath(path);
        var resolved = Directory.ResolveLinkTarget(fullPath, returnFinalTarget: true)?.FullName ?? fullPath;
        return resolved.Replace('\\', '/').ToLowerInvariant().TrimEnd('/');
    }

    /// <summary>
    /// Computes SHA-256 checksum of the provided string data.
    /// </summary>
    /// <param name="data">The string data to compute checksum for.</param>
    /// <returns>Hexadecimal string representation of the SHA-256 hash.</returns>
    public static string ComputeSha256(string data)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(data);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
