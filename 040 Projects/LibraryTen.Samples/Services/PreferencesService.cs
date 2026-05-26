// <copyright file="PreferencesService.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.Services
{
    using System.Globalization;

    /// <summary>
    /// Defines the <see cref="PreferencesService" />.
    /// Todo: Replace this with the much more simpler SettingsService
    /// </summary>
    public class PreferencesService : IPreferences
    {
        #region Fields

        /// <summary>
        /// Defines the LazyDefaultPreferencesInitializer.
        /// </summary>
        private static readonly Lazy<IPreferences> LazyDefaultPreferencesInitializer
            = new Lazy<IPreferences>(() =>
            {
                try
                {
                    return Microsoft.Maui.Storage.Preferences.Default;
                }
                catch (Exception)
                {
                    throw;
                }
            });

        /// <summary>
        /// Defines the LazyPreferencesServiceInitializer.
        /// </summary>
        private static readonly Lazy<PreferencesService> LazyPreferencesServiceInitializer = new Lazy<PreferencesService>(()
                                         => new PreferencesService());

        /// <summary>
        /// Defines the current.
        /// </summary>
        private static PreferencesService? current;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PreferencesService"/> class.
        /// </summary>
        public PreferencesService()
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the Current.
        /// </summary>
        public static PreferencesService Current
        {
            get
            {
                if (current == null)
                {
                    current = LazyPreferencesServiceInitializer.Value;
                }

                return current;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether use biometrics.
        /// </summary>
        public bool UseBiometrics
        {
            get
            {
                // We can just simple set the Default value to the Preferences store, the first time it is requested:
                if (!this.ContainsKey(nameof(this.UseBiometrics)))
                {
                    this.Set(nameof(this.UseBiometrics), false);
                }

                return this.Get<bool>(nameof(this.UseBiometrics));
            }

            set
            {
                this.Set(nameof(this.UseBiometrics), value);
            }
        }

        public string DefaultCurrency
        {
            get
            {
                if (!this.ContainsKey(nameof(this.DefaultCurrency)))
                {
                    var ri = new RegionInfo(System.Threading.Thread.CurrentThread.CurrentUICulture.LCID);
                    string currencySymbol = ri.ISOCurrencySymbol;

                    this.Set(nameof(this.DefaultCurrency), currencySymbol);
                }

                return this.Get<string>(nameof(this.DefaultCurrency));
            }

            set
            {
                this.Set(nameof(this.DefaultCurrency), value);
            }
        }

        /// <summary>
        /// Gets the Default.
        /// </summary>
        private IPreferences Default
        {
            get
            {
                try
                {
                    return LazyDefaultPreferencesInitializer.Value;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The Clear.
        /// </summary>
        /// <param name="sharedName">The sharedName<see cref="string"/>.</param>
        public void Clear(string? sharedName = null)
        {
            this.Default.Clear(sharedName);
        }

        /// <summary>
        /// The ContainsKey.
        /// </summary>
        /// <param name="key">The key<see cref="string"/>.</param>
        /// <param name="sharedName">The sharedName<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public bool ContainsKey(string key, string? sharedName = null)
        {
            return this.Default.ContainsKey(key, sharedName);
        }

        /// <summary>
        /// The Get.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="key">The key<see cref="string"/>.</param>
        /// <param name="defaultValue">The defaultValue<see cref="Type"/>.</param>
        /// <param name="sharedName">The sharedName<see cref="string"/>.</param>
        /// <returns>The default value/>.</returns>
        public T Get<T>(string key, T? defaultValue = default, string? sharedName = null)
        {
            // Ensure defaultValue is never null for value types or non-nullable reference types
            T valueToUse = defaultValue is null ? default! : defaultValue;
            return this.Default.Get<T>(key, valueToUse, sharedName);
        }

        /// <summary>
        /// The Remove.
        /// </summary>
        /// <param name="key">The key<see cref="string"/>.</param>
        /// <param name="sharedName">The sharedName<see cref="string"/>.</param>
        public void Remove(string key, string? sharedName = null)
        {
            this.Default.Remove(key, sharedName);
        }

        /// <summary>
        /// The Set.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="key">The key<see cref="string"/>.</param>
        /// <param name="value">The value type of the value/>.</param>
        /// <param name="sharedName">The sharedName<see cref="string"/>.</param>
        public void Set<T>(string key, T value, string? sharedName = null)
        {
            this.Default.Set<T>(key, value, sharedName);
        }

        #endregion
    }
}