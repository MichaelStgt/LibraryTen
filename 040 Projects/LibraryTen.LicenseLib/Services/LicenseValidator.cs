// <copyright file="LicenseValidator.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseLib.Services
{
    using System.Security.Cryptography;
    using System.Text;
    using LibraryTen.LicenseLib.Model;

    /// <summary>
    /// Defines the <see cref="LicenseValidator" />.
    /// </summary>
    public static class LicenseValidator
    {
        /// <summary>
        /// Generates a signature for the given customer and expiration date using HMAC-SHA256.
        /// </summary>
        /// <param name="customer">The customer<see cref="string"/>.</param>
        /// <param name="secretKey">The secretKey<see cref="string"/>.</param>
        /// <param name="expireDate">The expireDate<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string GenerateSignature(string customer, string secretKey, DateTime expireDate)
        {
            if (string.IsNullOrWhiteSpace(customer))
            {
                throw new ArgumentException("Customer name cannot be empty.", nameof(customer));
            }

            if (string.IsNullOrWhiteSpace(secretKey))
            {
                throw new ArgumentException("Secret key cannot be empty.", nameof(secretKey));
            }

            if (expireDate == default)
            {
                throw new ArgumentException("Expire date must be valid.", nameof(expireDate));
            }

            var payload = $"{customer}|{expireDate:O}";
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Validates a license by comparing its signature and checking expiry threshold.
        /// </summary>
        /// <param name="model">The model<see cref="LicenseModel"/>.</param>
        /// <param name="secretKey">The secretKey<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool ValidateLicense(LicenseModel model, string secretKey)
        {
            if (model == null)
            {
                return false;
            }

            var expectedSignature = GenerateSignature(model.CustomerName, secretKey, model.ExpiryDate);

            bool isValidSignature = model.Signature == expectedSignature;
            bool hasSufficientValidity = model.ExpiryDate.Date >= DateTime.UtcNow.AddMonths(2).Date;

            return isValidSignature && hasSufficientValidity;
        }
    }
}
