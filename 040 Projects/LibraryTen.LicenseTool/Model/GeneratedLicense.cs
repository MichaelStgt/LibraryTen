// <copyright file="GeneratedLicense.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool.Model
{
    using SQLite;

    /// <summary>
    /// Defines the <see cref="GeneratedLicense" />.
    /// </summary>
    public class GeneratedLicense
    {
        #region Properties

        /// <summary>
        /// Gets or sets the CreatedAt.
        /// </summary>
        public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("O");

        /// <summary>
        /// Gets or sets the CustomerId.
        /// </summary>
        [Indexed]
        public int CustomerId
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the ExpiryDate.
        /// </summary>
        public string ExpiryDate { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        [PrimaryKey]
        [AutoIncrement]
        public int Id
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the LicenseFilePath.
        /// </summary>
        public string LicenseFilePath { get; set; } = string.Empty;

        #endregion
    }
}
