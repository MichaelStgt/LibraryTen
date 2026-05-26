// <copyright file="Customer.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool.Model
{
    using SQLite;

    /// <summary>
    /// Defines the <see cref="Customer" />.
    /// </summary>
    public class Customer
    {
        #region Properties

        /// <summary>
        /// Gets or sets the CreatedAt.
        /// </summary>
        public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("O");

        /// <summary>
        /// Gets or sets the DefaultExpiryMonths.
        /// </summary>
        public int DefaultExpiryMonths { get; set; } = 12;

        /// <summary>
        /// Gets or sets the Email.
        /// </summary>
        public string? Email
        {
            get; set;
        }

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
        /// Gets or sets the LicenseCount.
        /// </summary>
        [Ignore]
        public int LicenseCount
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        [Indexed]
        // [Unique]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Note.
        /// </summary>
        public string? Note
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the UpdatedAt.
        /// </summary>
        public string UpdatedAt { get; set; } = DateTime.UtcNow.ToString("O");

        #endregion
    }
}
