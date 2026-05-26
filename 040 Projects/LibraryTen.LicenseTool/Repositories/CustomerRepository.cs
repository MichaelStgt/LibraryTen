// <copyright file="CustomerRepository.cs" company="Behr, Michael">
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
    /// Defines the <see cref="CustomerRepository" />.
    /// </summary>
    public class CustomerRepository
    {
        #region Fields

        /// <summary>
        /// Defines the db.
        /// </summary>
        private readonly SQLiteAsyncConnection db;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerRepository"/> class.
        /// </summary>
        /// <param name="database">The database<see cref="LicenseDatabase"/>.</param>
        public CustomerRepository(LicenseDatabase database)
        {
            this.db = database.Connection;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The DeleteAsync.
        /// </summary>
        /// <param name="c">The c<see cref="Customer"/>.</param>
        /// <returns>The <see cref="Task{int}"/>.</returns>
        public Task<int> DeleteAsync(Customer c) =>
            this.db.DeleteAsync(c);

        /// <summary>
        /// The GetAllAsync.
        /// </summary>
        /// <returns>The <see cref="Task{List{Customer}}"/>.</returns>
        public Task<List<Customer>> GetAllAsync() =>
            this.db.Table<Customer>().OrderBy(c => c.Name).ToListAsync();

        /// <summary>
        /// The GetAsync.
        /// </summary>
        /// <param name="id">The id<see cref="int"/>.</param>
        /// <returns>The <see cref="Task{Customer}"/>.</returns>
        public Task<Customer?> GetAsync(int id)
        {
#pragma warning disable CS8619 // Nullability of reference types in value doesn't match target type.
            return this.db.Table<Customer>().Where(c => c.Id == id).FirstOrDefaultAsync();
#pragma warning restore CS8619 // Nullability of reference types in value doesn't match target type.
        }

        /// <summary>
        /// The InsertAsync.
        /// </summary>
        /// <param name="c">The c<see cref="Customer"/>.</param>
        /// <returns>The <see cref="Task{int}"/>.</returns>
        public Task<int> InsertAsync(Customer c)
        {
            c.CreatedAt = DateTime.UtcNow.ToString("O");
            c.UpdatedAt = c.CreatedAt;
            return this.db.InsertAsync(c);
        }

        /// <summary>
        /// The UpdateAsync.
        /// </summary>
        /// <param name="c">The c<see cref="Customer"/>.</param>
        /// <returns>The <see cref="Task{int}"/>.</returns>
        public Task<int> UpdateAsync(Customer c)
        {
            c.UpdatedAt = DateTime.UtcNow.ToString("O");
            return this.db.UpdateAsync(c);
        }

        #endregion
    }
}
