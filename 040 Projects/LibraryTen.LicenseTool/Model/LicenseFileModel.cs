// <copyright file="LicenseFileModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool.Model
{
    using System;

    /// <summary>
    /// The license file model.
    /// </summary>
    public class LicenseFileModel
    {
        /// <summary>
        /// Gets or sets the customer name.
        /// </summary>
        /// <value>A string</value>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the expiry date.
        /// </summary>
        /// <value>A DateTime</value>
        public DateTime ExpiryDate
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the signature.
        /// </summary>
        /// <value>A string</value>
        public string Signature { get; set; } = string.Empty;
    }
}
