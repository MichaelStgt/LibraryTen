// <copyright file="CryptographyExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions.Cryptography
{
    using System;
    using System.IO;
    using System.Security.Cryptography;
    using System.Text;

    /// <summary>
    /// Defines the <see cref="CryptographyExtensions" />.
    /// </summary>
    public static class CryptographyExtensions
    {
        #region Constants

        /// <summary>
        /// Defines the Iterations.
        /// </summary>
        private const int Iterations = 600_000;

        #endregion

        #region Fields

        /// <summary>
        /// Defines the HashAlgorithm.
        /// </summary>
        private static readonly HashAlgorithmName HashAlgorithm = HashAlgorithmName.SHA256;

        /// <summary>
        /// Defines the Salt.
        /// </summary>
        private static readonly byte[] Salt = Encoding.UTF8.GetBytes("LibraryTen_Modern_Salt_2025");

        #endregion

        #region Methods

        /// <summary>
        /// The Decrypt.
        /// </summary>
        /// <param name="cipherText">The cipherText<see cref="string"/>.</param>
        /// <param name="key">The key<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string? Decrypt(this string? cipherText, string? key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return cipherText;
            }

            if (string.IsNullOrEmpty(cipherText))
            {
                return cipherText;
            }

            try
            {
                // var popOver = cipherText.convert
                byte[] fullCipher = Convert.FromBase64String(cipherText);

                using Aes aes = Aes.Create();
                aes.KeySize = 256;
                aes.Key = Rfc2898DeriveBytes.Pbkdf2(key, Salt, Iterations, HashAlgorithm, 32);

                // 1. Extract IV (the first 16 bytes of the saved data)
                byte[] iv = new byte[16];
                Array.Copy(fullCipher, 0, iv, 0, iv.Length); //
                aes.IV = iv; // We don't generate a new one here, we use the saved one!

                // 2. Get the actual encrypted data (everything after byte 16)
                int cipherBytesLength = fullCipher.Length - iv.Length;
                byte[] cipherBytes = new byte[cipherBytesLength];
                Array.Copy(fullCipher, iv.Length, cipherBytes, 0, cipherBytesLength); //

                // Extract IV (first 16 bytes)
                //byte[] iv = new byte[16];
                //Array.Copy(fullCipher, 0, iv, 0, iv.Length);
                //aes.IV = iv;

                //// Get the actual encrypted data (everything after the IV)
                //int cipherBytesLength = fullCipher.Length - iv.Length;
                //byte[] cipherBytes = new byte[cipherBytesLength];
                //Array.Copy(fullCipher, iv.Length, cipherBytes, 0, cipherBytesLength);

                using var ms = new MemoryStream();
                using (var decryptor = aes.CreateDecryptor())
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write))
                {
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                    cs.FlushFinalBlock();
                }

                return Encoding.Unicode.GetString(ms.ToArray());
            }
            catch (Exception)
            {
                // If it's not valid Base64 or decryption fails, return as-is
                return cipherText;
            }
        }

        /// <summary>
        /// The Encrypt.
        /// </summary>
        /// <param name="plainText">The plainText<see cref="string"/>.</param>
        /// <param name="key">The key<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string? Encrypt(this string? plainText, string? key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return plainText;
            }

            if (string.IsNullOrEmpty(plainText))
            {
                return plainText;
            }

            using Aes aes = Aes.Create();
            aes.KeySize = 256;
            aes.Key = Rfc2898DeriveBytes.Pbkdf2(key, Salt, Iterations, HashAlgorithm, 32);
            aes.GenerateIV();
            byte[] iv = aes.IV;

            using var ms = new MemoryStream();
            ms.Write(iv, 0, iv.Length); // Store IV at the start

            using (var encryptor = aes.CreateEncryptor())
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            {
                byte[] plainBytes = Encoding.Unicode.GetBytes(plainText);
                cs.Write(plainBytes, 0, plainBytes.Length);
                cs.FlushFinalBlock(); // Ensure all data is written before converting to array
            }

            return Convert.ToBase64String(ms.ToArray());
        }

        #endregion
    }
}
