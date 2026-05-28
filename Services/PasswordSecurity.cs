using System.Security.Cryptography;

namespace Airbnb.Services
{
    internal static class PasswordSecurity
    {
        private const string Algorithm = "pbkdf2-sha256";
        private const int CurrentIterations = 100_000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, CurrentIterations, HashAlgorithmName.SHA256, HashSize);

            return string.Join(
                "$",
                Algorithm,
                CurrentIterations,
                Convert.ToBase64String(salt),
                Convert.ToBase64String(hash));
        }

        public static bool VerifyPassword(string password, string storedPassword, out bool needsUpgrade)
        {
            needsUpgrade = false;

            if (!IsHashedPassword(storedPassword))
            {
                needsUpgrade = true;
                return string.Equals(password, storedPassword, StringComparison.Ordinal);
            }

            var parts = storedPassword.Split('$');
            if (parts.Length != 4 || !int.TryParse(parts[1], out var iterations))
            {
                return false;
            }

            try
            {
                var salt = Convert.FromBase64String(parts[2]);
                var expectedHash = Convert.FromBase64String(parts[3]);
                var actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);

                needsUpgrade = iterations < CurrentIterations;
                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static bool IsHashedPassword(string value) =>
            value.StartsWith($"{Algorithm}$", StringComparison.Ordinal);
    }
}
