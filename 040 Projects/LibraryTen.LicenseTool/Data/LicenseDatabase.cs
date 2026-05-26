// <copyright file="LicenseDatabase.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool.Data
{
    using LibraryTen.LicenseTool.Model;
    using SQLite;

    /// <summary>
    /// The license database.
    /// </summary>
    public class LicenseDatabase
    {
        /// <summary>
        /// The db name.
        /// </summary>
        private const string DbName = "license_tool.db3";

        /// <summary>
        /// The db.
        /// </summary>
        private readonly SQLiteAsyncConnection db;

        /// <summary>
        /// Initializes a new instance of the <see cref="LicenseDatabase"/> class.
        /// </summary>
        public LicenseDatabase()
        {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                DbName);

            this.db = new SQLiteAsyncConnection(dbPath);

            // Run migrations
            this.db.CreateTableAsync<Customer>().Wait();
            this.db.CreateTableAsync<GeneratedLicense>().Wait();
        }

        /// <summary>
        /// Gets the connection.
        /// </summary>
        /// <value>A SQLiteAsyncConnection</value>
        public SQLiteAsyncConnection Connection => this.db;
    }
}
