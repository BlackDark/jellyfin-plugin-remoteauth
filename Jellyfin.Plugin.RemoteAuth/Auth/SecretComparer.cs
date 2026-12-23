using System.Security.Cryptography;
using System.Text;

namespace Jellyfin.Plugin.RemoteAuth.Auth;

/// <summary>
/// Constant-time comparison. The length check leaks whether lengths match, which is
/// acceptable for a shared secret.
/// </summary>
public static class SecretComparer
{
    public static bool Equals(string? a, string? b)
    {
        if (a == null || b == null)
        {
            return false;
        }

        var aBytes = Encoding.UTF8.GetBytes(a);
        var bBytes = Encoding.UTF8.GetBytes(b);

        if (aBytes.Length != bBytes.Length)
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(aBytes, bBytes);
    }
}
