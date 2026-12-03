using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using MVP_1B2.Models;

namespace MVP_1B2.Services
{
    public sealed class PprlTokenService : IPprlTokenService
    {
        private readonly byte[] _key;

        public PprlTokenService(IConfiguration configuration)
        {
            var encodedKey =
                configuration["Pprl:SharedHmacKey"]
                ?? throw new InvalidOperationException(
                    "PPRL HMAC key is missing.");

            _key = Convert.FromBase64String(encodedKey);

            if (_key.Length != 32)
            {
                throw new InvalidOperationException(
                    "PPRL HMAC key must be exactly 32 bytes.");
            }
        }

        public PprlTokenRecord CreateTokens(
            string sourceSystem,
            Guid sourceRecordId,
            string? name,
            string? email,
            string? phoneNumber,
            DateTime? dateOfBirth)
        {
            string normalizedName =
                NormalizeName(name);

            string normalizedEmail =
                NormalizeEmail(email);

            string normalizedPhone =
                NormalizePhone(phoneNumber);

            string? normalizedDob = null;

            if (dateOfBirth.HasValue &&
                dateOfBirth.Value != DateTime.MinValue)
            {
                normalizedDob =
                    dateOfBirth.Value.ToString(
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture);
            }

            return new PprlTokenRecord
            {
                SourceSystem = sourceSystem,
                SourceRecordID = sourceRecordId,

                EmailDobToken = CreateToken(
                    "email-dob",
                    normalizedEmail,
                    normalizedDob),

                PhoneDobToken = CreateToken(
                    "phone-dob",
                    normalizedPhone,
                    normalizedDob),

                NameDobToken = CreateToken(
                    "name-dob",
                    normalizedName,
                    normalizedDob),

                CreatedAtUtc = DateTime.UtcNow
            };
        }

        private string? CreateToken(
            string purpose,
            params string?[] values)
        {
            // Never generate tokens from missing values.
            if (values.Any(string.IsNullOrWhiteSpace))
            {
                return null;
            }

            // Include purpose and version to separate token types.
            string canonicalData =
                $"MVP1B2-PPRL|v1|{purpose}|" +
                string.Join("\u001F", values);

            byte[] input =
                Encoding.UTF8.GetBytes(canonicalData);

            byte[] hash =
                HMACSHA256.HashData(_key, input);

            return Convert.ToHexString(hash);
        }

        private static string NormalizeName(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            string normalized = value
                .Normalize(NormalizationForm.FormKC)
                .ToLowerInvariant();

            normalized = Regex.Replace(
                normalized,
                @"[^\p{L}\p{N}]+",
                " ");

            return Regex.Replace(
                normalized,
                @"\s+",
                " ").Trim();
        }

        private static string NormalizeEmail(string? value)
        {
            return (value ?? string.Empty)
                .Trim()
                .ToLowerInvariant();
        }

        private static string NormalizePhone(string? value)
        {
            return new string(
                (value ?? string.Empty)
                .Where(char.IsDigit)
                .ToArray());
        }
    }
}
