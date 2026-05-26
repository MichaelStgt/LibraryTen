// <copyright file="GeneratedLicenseRepository.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool.Repositories
{
    using LibraryTen.LicenseTool.Data;
    using LibraryTen.LicenseTool.Model;
    using SQLite;

    /// <summary>
    /// The generated license repository.
    /// </summary>
    public class GeneratedLicenseRepository
    {
        /// <summary>
        /// The db.
        /// </summary>
        private readonly SQLiteAsyncConnection db;

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneratedLicenseRepository"/> class.
        /// </summary>
        /// <param name="database">The database.</param>
        public GeneratedLicenseRepository(LicenseDatabase database)
        {
            this.db = database.Connection;
        }

        /// <summary>
        /// Count for customer asynchronously.
        /// </summary>
        /// <param name="customerId">The customer id.</param>
        /// <returns><![CDATA[Task<int>]]></returns>
        public Task<int> CountForCustomerAsync(int customerId) =>
        this.db.Table<GeneratedLicense>()
          .Where(x => x.CustomerId == customerId)
          .CountAsync();

        /// <summary>
        /// Get for customer asynchronously.
        /// </summary>
        /// <param name="customerId">The customer id.</param>
        /// <returns><![CDATA[Task<List<GeneratedLicense>>]]></returns>
        public Task<List<GeneratedLicense>> GetForCustomerAsync(int customerId) =>
            this.db.Table<GeneratedLicense>()
              .Where(x => x.CustomerId == customerId)
              .OrderByDescending(x => x.CreatedAt)
              .ToListAsync();

        /// <summary>
        /// Inserts and return a task of type integer asynchronously.
        /// </summary>
        /// <param name="license">The license.</param>
        /// <returns><![CDATA[Task<int>]]></returns>
        public Task<int> InsertAsync(GeneratedLicense license) =>
            this.db.InsertAsync(license);
    }
}
