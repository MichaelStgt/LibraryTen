// <copyright file="ConverterSampleViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Diagnostics;
    using System.Globalization;
    using System.Reflection;
    using System.Security.Cryptography;
    using System.Text;
    using System.Windows.Input;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using LibraryTen.Extensions.Cryptography;
    using LibraryTen.Samples.Model;
    using LibraryTen.Samples.Services;
    using MVVMBaseTen.Common;

    public partial class ConverterSampleViewModel : ObservableViewModel, ITransientDependency
    {
        #region Fields

        private readonly IReadOnlyDictionary<string, Color> colors = ColorExtensions.GetNamedColorList();

        private string _encryptedSecret;

        private string clearString = string.Empty;//  "This is a clear text string.";

        private int counter = 0;

        private CultureInfo cultureInfo = Thread.CurrentThread.CurrentUICulture;

        private string? decryptedString = string.Empty;

        private string? encryptedString = string.Empty;

        private bool isToggled = false;

        private Color? selectedColor;

        private object? selectedColorCombination;

        private int selectedColorIndex = 0;

        private string? selectedRegion;

        private WeekDays weekDays;

        #endregion

        #region Constructors

        public ConverterSampleViewModel()
        {

            this._encryptedSecret = "Initial Encrypted Value will appear here";

            this.ShowSecretCommand = new Command(async () =>
            {
                bool? v = await Application.Current.DisplayAlert("Stored Value",
                    $"The actual property value is:\n{this.EncryptedSecret}", accept: "OK");
                bool? x = v;
            });

            this.SelectedColorIndex = RandomNumberGenerator.GetInt32(this.ColorNames.Count);
            this.SelectedColorCombination = this.ColorCombinationNames[this.SelectedColorIndex];
            this.SelectedColor = this.Colors[this.ColorNames[this.SelectedColorIndex]];
            Random r = new Random();
            this.SelectedRegion = Thread.CurrentThread.CurrentCulture.Name;
            // this.DateTimeFormatInfo = Thread.CurrentThread.CurrentCulture.DateTimeFormat;
            // this.FullDateTimePattern = this.DateTimeFormatInfo.FullDateTimePattern;
            // this.CultureInfo = new CultureInfo(this.selectedRegion);
            if (FakeDataSource.Current != null)
            {
                this.ItemCollection = new ObservableCollection<BindingItem>(FakeDataSource.Current.ItemCollection); // FakeDataSource.Current?.ItemCollection ?? new ObservableCollection<BindingItem>();
            }

            var timer = Application.Current?.Dispatcher.CreateTimer();
            timer?.Interval = TimeSpan.FromMilliseconds(17);
            timer?.Tick += (s, e) => Application.Current?.Dispatcher.Dispatch(() =>
            this.Count++);
            timer?.Start();

            this.StringArray = FakeDataSource.Current?.StringArray ?? Array.Empty<string>();

            this.Regions = new string[]
            {
                "C#",
                "JavaScript",
                "TypeScript",
                "Python",
                "Java",
                "C++",
                "Ruby",
                "Swift",
                "Kotlin",
                "Go",
                "Rust"
            };

            this.Regions = new string[]
            {
                "en-US",
                "en-GB",
                "fr-FR",
                "en-CA",
                "fr-CA",
                "es-ES",
                "es-MX",
                "de-DE",
                "it-IT",
                "ja-JP"
            };

            this.WeekDays = WeekDays.Monday | WeekDays.Wednesday | WeekDays.Friday;
        }

        #endregion

        #region Properties

        public IReadOnlyList<string> AllStates { get; } = Enum.GetNames<IssueState>();

        public string ClearString
        {
            get => this.clearString;
            set
            {
                if (value != null)
                {
                    this.SetProperty(ref this.clearString, value);
                    Debug.WriteLine($"ClearString set to: {this.clearString}");
                    try
                    {
                        this.encryptedString = value;
                        // clearString.Encrypt("SampleKey123");
                        this.OnPropertyChanged(nameof(this.EncryptedString));
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Encryption failed: {ex.Message}");
                    }
                }
            }
        }

        public IReadOnlyList<object?> ColorCombinationNames
        {
            get
            {
                return this.colors.Select(kv =>
                {
                    return new ColorCombination(kv.Key, kv.Value);
                }).ToList();
            }
        }

        public List<string> ColorNames
        {
            get
            {
                return [.. this.colors.Keys];
            }
        }

        public IReadOnlyDictionary<string, Color> Colors
        {
            get
            {
                return this.colors;
            }
        }

        [ObservableProperty]
        public partial double CompareToValue { get; set; } = 4.0d;

        [ObservableProperty]
        public partial long Count { get; set; } = 10;

        public CultureInfo CultureInfo
        {
            get => this.cultureInfo;
            set
            {
                this.SetProperty(ref this.cultureInfo, value);
                Thread.CurrentThread.CurrentUICulture = value;
                Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture; // new System.Globalization.CultureInfo("en-US");
                Application.Current?.Dispatcher.Dispatch(async () =>
                {
                    if (this.ItemCollection.Count > 0)
                    {

                        this.ItemCollection.Clear();
                        await Task.Delay(500);

                        // this.OnPropertyChanged(nameof(this.ItemCollection));
                        // this.ItemCollection = FakeDataSource.Current?.ItemCollection;
                        if (FakeDataSource.Current != null)
                        {
                            this.ItemCollection = new ObservableCollection<BindingItem>(FakeDataSource.Current.ItemCollection);
                        }
                        // this.OnPropertyChanged(nameof(this.ItemCollection));
                        //Debug.WriteLine($"SelectedRegion changed to: {this.selectedRegion}");
                    }
                });
            }
        }

        [ObservableProperty]
        public partial DateTimeFormatInfo? DateTimeFormatInfo
        {
            get; set;
        }

        [ObservableProperty]
        public partial string? DateTimePattern
        {
            get; set;
        }

        [ObservableProperty]
        public partial decimal DecimalInput { get; set; } = 10.45678m;

        public string? DecryptedString
        {
            get => this.decryptedString;
            set
            {
                this.SetProperty(ref this.decryptedString, value);
            }
        }

        [ObservableProperty]
        public partial double DoubleInput { get; set; } = 10.45678d;

        public string EncryptedSecret
        {
            get => this._encryptedSecret;
            set
            {
                if (this._encryptedSecret != value)
                {
                    this._encryptedSecret = value;
                    this.OnPropertyChanged();
                }
            }
        }

        public string? EncryptedString
        {
            get => this.encryptedString;
            set
            {
                if (value != null)
                {
                    this.SetProperty(ref this.encryptedString, value);
                    Debug.WriteLine($"EncryptedString set to: {this.encryptedString}");

                    // SetProperty(ref encryptedString, value);

                    try
                    {
                        this.decryptedString = this.encryptedString.Decrypt("SampleKey123");

                        this.OnPropertyChanged(nameof(this.DecryptedString));
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Decryption failed: {ex.Message}");
                    }
                }
            }
        }

        [ObservableProperty]
        public partial float FloatInput { get; set; } = 10.45678f;

        [ObservableProperty]
        public partial double Input { get; set; } = 10.456;

        [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "<Pending>")]
        public Func<object, bool> IsPrimeFunc => IsPrime;

        public bool IsToggled
        {
            get => this.isToggled;
            set
            {
                this.SetProperty(ref this.isToggled, value);
            }
        }

        [ObservableProperty]
        public partial ObservableCollection<BindingItem> ItemCollection { get; set; } = new ObservableCollection<BindingItem>();

        public IReadOnlyCollection<MyDevicePlatform> Platforms { get; } = Enum.GetValues<MyDevicePlatform>();

        [ObservableProperty]
        public partial string[] Regions
        {
            get; set;
        }

        public Color? SelectedColor
        {
            get => this.selectedColor; set => this.SetProperty(ref this.selectedColor, value);
        }

        public object? SelectedColorCombination
        {
            get
            {
                return this.selectedColorCombination;
            }
            set
            {
                this.SetProperty(ref this.selectedColorCombination, value);

                if (value is ColorCombination cc)
                {
                    this.SelectedColor = cc.Color;
                }
            }
        }

        public int SelectedColorIndex
        {
            get
            {
                return this.selectedColorIndex;
            }
            set
            {
                this.SetProperty(ref this.selectedColorIndex, value);
            }
        }

        [ObservableProperty]
        public partial int SelectedIndex
        {
            get; set;
        }

        [ObservableProperty]
        public partial MyDevicePlatform SelectedPlatform { get; set; } = Enum.Parse<MyDevicePlatform>(DeviceInfo.Platform.ToString(), true);

        public string? SelectedRegion
        {
            get
            {
                return this.selectedRegion;
            }
            set
            {
                this.SetProperty(ref this.selectedRegion, value);
                if (!string.IsNullOrEmpty(this.selectedRegion))
                {
                    this.CultureInfo = new CultureInfo(this.selectedRegion);
                }
            }
        }

        [ObservableProperty]
        public partial IssueState SelectedState { get; set; } = IssueState.Open;

        [ObservableProperty]
        public partial object? SelectedString
        {
            get; set;
        }

        public ICommand ShowSecretCommand
        {
            get;
        }

        [ObservableProperty]
        public partial double SliderValue { get; set; } = 50;

        [ObservableProperty]
        public partial /*IEnumerable<object?> */ string[] StringArray
        {
            get; set;
        }

        [ObservableProperty]
        public partial string StringInput { get; set; } = "10,45678";

        // [ObservableProperty]

        public WeekDays WeekDays
        {
            get
            {
                return this.weekDays;
            }
            set
            {
                this.SetProperty(ref this.weekDays, value);
                Debug.WriteLine($"WeekDays changed to: {this.weekDays}");
            }
        }

        [ObservableProperty]
        public partial double X0 { get; set; } = 10;

        [ObservableProperty]
        public partial double X1 { get; set; } = 20;

        [ObservableProperty]
        public partial double X2 { get; set; } = 30;

        #endregion

        #region Methods

        private static bool IsPrime(object number)
        {
            if (number is not int intNumber || intNumber < 2)
            {
                return false;
            }
            for (var i = 2; i <= Math.Sqrt(intNumber); i++)
            {
                if (intNumber % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        [RelayCommand]
        private void AddItem()
        {
            this.ItemCollection.Add(new Model.BindingItem
            {
                Name = $"Item {this.counter}",
                Count = this.counter
            });

            this.counter++;
        }

        [RelayCommand]
        private void ColorSelected(object? color)
        {
            if (color is string colorName && this.colors.TryGetValue(colorName, out var selected))
            {
                this.SelectedColor = selected;
            }
        }

        [RelayCommand]
        private void RemoveItem(BindingItem? item = null)
        {
            if (this.ItemCollection.Count == 0)
            {
                return;
            }

            if (item is null)
            {
                this.ItemCollection.Remove(this.ItemCollection.Last());
                return;
            }

            this.ItemCollection.Remove(item);
        }

        [RelayCommand]
        private void Toggle()
        {
            this.IsToggled = !this.IsToggled;
        }

        #endregion
    }
}
