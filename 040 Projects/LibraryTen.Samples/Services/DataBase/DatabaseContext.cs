// <copyright file="DatabaseContext.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.Services
{
    using Microsoft.EntityFrameworkCore.Metadata.Internal;
    using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
    using MVVMBase.Abstractions;
    using SQLite;
    using System.Linq.Expressions;

    /// <summary>
    /// Defines the <see cref="DatabaseContext" />.
    /// </summary>
    public class DatabaseContext : IAsyncDisposable
    {
        public DatabaseContext()
        {
            this.InitializeAsync();
            // Debug.WriteLine($"Database Path: {Db
            Debug.WriteLine($"Database Path: {DbPath}");
        }

        public void InitializeAsync()
        {
            try
            {
                IEnumerable<Type> models = this.GetTypes<TableData>();

                foreach (Type t in models)
                {
                    this.DefineTable(t).ConfigureAwait(false);
                }

                // this.DefineTable<ItemModel>().ConfigureAwait(false);
                // this.InitializeBaseDataAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                string error = $"Error in Class {this.GetType().Name}, Method {nameof(this.InitializeAsync)}" + Environment.NewLine;
                error += $"Stacktrace: {ex.StackTrace}" + Environment.NewLine;
                error += $"Original Message: {ex.Message}" + Environment.NewLine;
                error += $"Inner Exception: {ex.InnerException}" + Environment.NewLine;

                if (Debugger.IsAttached)
                {
                    Debug.WriteLine(error);
                }

                throw;
            }
        }

        //public Task InitializeBaseDataAsync()
        //{
        //    return Task.CompletedTask;
        //}

        private async Task DefineTable(Type type)
        {
            string tableName = type.Name;

            try
            {
                if (!this.Connection.TableMappings.Any(m => m.MappedType.Name == tableName))
                {
                    try
                    {
                        await this.Connection.CreateTablesAsync(CreateFlags.None, type).ConfigureAwait(false);
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #region Constants

        /// <summary>
        /// Defines the DbName.
        /// </summary>
        private const string DbName = "SQLiteDB.db3";

        #endregion

        #region Fields

        /// <summary>
        /// Defines the connection.
        /// </summary>
        private SQLiteAsyncConnection? connection;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the DbPath.
        /// </summary>
        private static string DbPath => Path.Combine(FileSystem.AppDataDirectory, DbName);

        /// <summary>
        /// Gets the Connection.
        /// </summary>
        private SQLiteAsyncConnection Connection =>
            (this.connection ??= new SQLiteAsyncConnection(DbPath,
            SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.SharedCache));

        #endregion

        #region Methods

        /// <summary>
        /// The AddItemAsync.
        /// </summary>
        /// <typeparam name="TTable">.</typeparam>
        /// <param name="item">The item<see cref="TTable"/>.</param>
        /// <returns>The <see cref="Task{bool}"/>.</returns>
        public async Task<bool> Exists<TTable>(Expression<Func<TTable, bool>> expression)
            where TTable : class, new()
        {
            try
            {
                TTable item = await this.Connection.Table<TTable>()
                   .FirstOrDefaultAsync(expression).ConfigureAwait(false);

                return item != null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in {nameof(this.Exists)}: {ex.Message}", ex.InnerException);
            }
        }

        public async Task<bool> Exists<TTable>(object? primaryKey)
            where TTable : class, new()
        {
            try
            {
                var item = await this.Connection.GetAsync<TTable>(primaryKey).ConfigureAwait(false);
                return item != null;

                //TTable item = await this.Connection.Table<TTable>()
                //   .FirstAsync(w => w.Id == id).ConfigureAwait(false);

                //return item != null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in {nameof(this.Exists)}: {ex.Message}", ex.InnerException);
            }

        }

        /// <summary>
        /// The AddItemAsync.
        /// </summary>
        /// <typeparam name="TTable">.</typeparam>
        /// <param name="item">The item<see cref="TTable"/>.</param>
        /// <returns>The <see cref="Task{bool}"/>.</returns>
        public async Task<bool> AddItemAsync<TTable>(TTable item)
            where TTable : class, new()
        {
            try
            {
                var x = await this.Connection.InsertAsync(item);
                if (x > 0)
                {
                    return true;
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return false;
        }

        //private async Task<TResult> Execute<TTable, TResult>(Func<Task<TResult>> action)
        //    where TTable : class, new()
        //{
        //    await this.CreateTableIfNotExists<TTable>();
        //    return await action();
        //}

        /// <summary>
        /// The DeleteItemAsync.
        /// </summary>
        /// <typeparam name="TTable">.</typeparam>
        /// <param name="item">The item<see cref="TTable"/>.</param>
        /// <returns>The <see cref="Task{bool}"/>.</returns>
        public async Task<bool> DeleteItemAsync<TTable>(TTable item)
            where TTable : class, new()
        {
            // await this.CreateTableIfNotExists<TTable>();
            return await this.Connection.DeleteAsync(item) > 0;
        }

        /// <summary>
        /// The DeleteItemByKeyAsync.
        /// </summary>
        /// <typeparam name="TTable">.</typeparam>
        /// <param name="primaryKey">The primaryKey<see cref="object"/>.</param>
        /// <returns>The <see cref="Task{bool}"/>.</returns>
        public async Task<bool> DeleteItemByKeyAsync<TTable>(object primaryKey)
            where TTable : class, new()
        {
            // await this.CreateTableIfNotExists<TTable>();
            return await this.Connection.DeleteAsync<TTable>(primaryKey) > 0;
        }

        /// <summary>
        /// The DisposeAsync.
        /// </summary>
        /// <returns>The <see cref="ValueTask"/>.</returns>
        public async ValueTask DisposeAsync()
        {
            if (this.Connection != null)
            {
                await this.Connection.CloseAsync();
            }
        }

        /// <summary>
        /// The GetAllAsync.
        /// </summary>
        /// <typeparam name="TTable">.</typeparam>
        /// <returns>The <see cref="Task{IEnumerable{TTable}}"/>.</returns>
        public async Task<IEnumerable<TTable>> GetAllAsync<TTable>()
            where TTable : class, new()
        {
            var table = await this.GetTableAsync<TTable>();
            return await table.ToListAsync();
        }

        /// <summary>
        /// The GetFileteredAsync.
        /// </summary>
        /// <typeparam name="TTable">.</typeparam>
        /// <param name="predicate">The predicate<see cref="Expression{Func{TTable, bool}}"/>.</param>
        /// <returns>The <see cref="Task{IEnumerable{TTable}}"/>.</returns>
        public async Task<IEnumerable<TTable>> GetFileteredAsync<TTable>(Expression<Func<TTable, bool>> predicate) where TTable : class, new()
        {
            var table = await this.GetTableAsync<TTable>();
            return await table.Where(predicate).ToListAsync();
        }

        /// <summary>
        /// The GetItemByKeyAsync.
        /// </summary>
        /// <typeparam name="TTable">.</typeparam>
        /// <param name="primaryKey">The primaryKey<see cref="object"/>.</param>
        /// <returns>The <see cref="Task{TTable}"/>.</returns>
        public async Task<TTable> GetItemByKeyAsync<TTable>(object primaryKey) where TTable : class, new()
        {
            //await CreateTableIfNotExists<TTable>();
            //return await Connection.GetAsync<TTable>(primaryKey);
            TTable table = await this.Connection.GetAsync<TTable>(primaryKey);
            return table;
        }

        /// <summary>
        /// The UpdateItemAsync.
        /// </summary>
        /// <typeparam name="TTable">.</typeparam>
        /// <param name="item">The item<see cref="TTable"/>.</param>
        /// <returns>The <see cref="Task{bool}"/>.</returns>
        public async Task<bool> UpdateItemAsync<TTable>(TTable item) where TTable
            : class, new()
        {
            // await this.CreateTableIfNotExists<TTable>();
            var x = await this.Connection.UpdateAsync(item);
            return x > 0;
            // return await this.Connection.UpdateAsync(item) > 0;
        }

        public SQLite.TableMapping Shema;

        /// <summary>
        /// The CreateTableIfNotExists.
        /// </summary>
        /// <typeparam name="TTable">.</typeparam>
        /// <returns>The <see cref="Task"/>.</returns>
        private async Task CreateTableIfNotExists<TTable>() where TTable : class, new()
        {
            string tableName = typeof(TTable).Name;
            if (!this.Connection.TableMappings.Any(m => m.MappedType.Name == tableName))
            {
                try
                {
                    CreateTableResult result = await this.Connection.CreateTableAsync<TTable>(CreateFlags.None);
                    if (result == CreateTableResult.Created)
                    {
                        this.Shema = await this.Connection.GetMappingAsync(typeof(TTable));
                    }
                    else if (result == CreateTableResult.Migrated)
                    {
                        this.Shema = await this.Connection.GetMappingAsync(typeof(TTable));
                    }
                    else
                    {
                        Debug.WriteLine("Something went wrong while creating or migrating the table.");
                    }
                    // await this.Connection.CreateTablesAsync(CreateFlags.None, type).ConfigureAwait(false);
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// The GetTableAsync.
        /// </summary>
        /// <typeparam name="TTable">.</typeparam>
        /// <returns>The <see cref="Task{AsyncTableQuery{TTable}}"/>.</returns>
        private async Task<AsyncTableQuery<TTable>> GetTableAsync<TTable>()
            where TTable : class, new()
        {
            await this.CreateTableIfNotExists<TTable>();
            return this.Connection.Table<TTable>();
        }

        #endregion
    }
}
