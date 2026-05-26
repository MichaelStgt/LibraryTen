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
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;

    /// <summary>
    /// Defines the <see cref="CryptographyExtensions" />.
    /// The Methods used by this extension are described here:
    /// <Remarks>
    /// <![CDATA[
    /// https://stackoverflow.com/questions/10168240/encrypting-decrypting-a-string-in-c-sharp
    /// more examples can be found here:
    /// https://docs.microsoft.com/en-us/dotnet/api/system.security.cryptography.rijndael?redirectedfrom=MSDN&view=net-5.0
    /// https://docs.microsoft.com/en-us/dotnet/api/system.security.cryptography.rsacryptoserviceprovider?redirectedfrom=MSDN&view=net-5.0.
    /// ]]>
    /// </Remarks>
    /// </summary>
    public static class CryptographyExtensions
    {
        #region Fields

        ///// <summary>
        ///// Defines the md5.
        ///// </summary>
        // private static MD5 md5;

        #endregion Fields

        #region Methods

        /// <summary>
        /// The Decrypt.
        /// </summary>
        /// <param name="encryptedString">The encrypted string that should be decrypted<see cref="string"/>.</param>
        /// <param name="key">The key<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0230:Use UTF-8 string literal", Justification = "<Pending>")]
        public static string Decrypt(this string encryptedString, string key)
        {
            try
            {
                string cipherText = encryptedString.Replace(' ', '+');
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using (Aes encryptor = Aes.Create())
                {
                    // Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    // Todo: Test the new Constructor
                    int iterations = 1000;

                    var pdb2 = Rfc2898DeriveBytes.Pbkdf2(key, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 }, iterations, HashAlgorithmName.SHA1, 32);
                    var pdb3 = Rfc2898DeriveBytes.Pbkdf2(key, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 }, iterations, HashAlgorithmName.SHA1, 16);
                    encryptor.Key = pdb2;
                    encryptor.IV = pdb3;

                    //Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 }, iterations, HashAlgorithmName.SHA1);
                    //encryptor.Key = pdb.GetBytes(32);
                    //encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                        }

                        cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    }

                    // throw new NotImplementedException();
                }


                return cipherText;

            }
            catch (System.FormatException)
            {
                return null;
            }
            catch (Exception)
            {
                return encryptedString;
            }
        }

        /// <summary>
        /// The Encrypt.
        /// </summary>
        /// <param name="toEncryptString">The string to encrypt<see cref="string"/>.</param>
        /// <param name="key">The key<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0230:Use UTF-8 string literal", Justification = "<Pending>")]
        public static string Encrypt(this string toEncryptString, string key)
        {
            try
            {
                string clearText = toEncryptString;
                byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
                using (Aes encryptor = Aes.Create())
                {
                    // Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    // Todo: Test the new Constructor
                    int iterations = 1000;

                    var pdb = Rfc2898DeriveBytes.Pbkdf2(key, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 }, iterations, HashAlgorithmName.SHA1, 32);
                    var pdb3 = Rfc2898DeriveBytes.Pbkdf2(key, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 }, iterations, HashAlgorithmName.SHA1, 16);
                    encryptor.Key = pdb;
                    encryptor.IV = pdb3;

                    //Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(key, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 }, iterations, HashAlgorithmName.SHA1);
                    //encryptor.Key = pdb.GetBytes(32);
                    //encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(clearBytes, 0, clearBytes.Length);
                        }

                        clearText = Convert.ToBase64String(ms.ToArray());
                    }
                }

                return clearText;
            }
            catch (Exception)
            {
                return toEncryptString;
            }
        }

        /// <summary>
        /// The MD5EncryptString.
        /// </summary>
        /// <param name="value">The value<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string MD5EncryptString(this string value)
        {
            byte[] passowordhash = MD5.HashData(Encoding.UTF8.GetBytes(value.Trim()));

            string encryptedPassword = string.Concat(passowordhash.Select(x => x.ToString("x2")));

            return encryptedPassword;

            //MD5 md5 = MD5.Create(/*"MD5"*/);

            //// if (md5 == null)
            //// {
            ////    md5 = MD5.Create("MD5");
            //// }

            //byte[] passowordhash = md5.ComputeHash(Encoding.UTF8.GetBytes(value.Trim()));

            //string encryptedPassword = string.Concat(passowordhash.Select(x => x.ToString("x2")));

            //return encryptedPassword;
        }

        #endregion Methods
    }
}