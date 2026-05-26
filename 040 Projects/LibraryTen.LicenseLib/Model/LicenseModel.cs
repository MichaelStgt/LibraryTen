// <copyright file="LicenseModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseLib.Model
{
    /// <summary>
    /// The license model.
    /// </summary>
    public class LicenseModel
    {
        /// <summary>
        /// Gets or sets the customer name.
        /// </summary>
        /// <value>A <see langword="string"/>.</value>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the expiry date.
        /// </summary>
        /// <value>A DateTime.</value>
        public DateTime ExpiryDate
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the signature.
        /// </summary>
        /// <value>A string.</value>
        public string Signature { get; set; } = string.Empty;

        /// <summary>
        /// Gets a value indicating whether expired.
        /// </summary>
        /// <value>A bool.</value>
        public bool IsExpired => DateTime.UtcNow > this.ExpiryDate;
    }
}