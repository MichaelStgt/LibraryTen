// <copyright file="FakeDataSource.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.Services
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Text;

    /// <summary>
    /// The fake data source.
    /// </summary>
    partial class FakeDataSource : ObservableObject
    {
        #region Fields

        /// <summary>
        /// The current.
        /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        private static FakeDataSource current;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        /// <summary>
        /// Defines the counter.
        /// </summary>
        private readonly int counter = 0;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="FakeDataSource"/> class.
        /// </summary>
        public FakeDataSource()
        {
            Random r = new Random();

            this.ItemCollection =
            new List<BindingItem>
            {
                //new BindingItem() { Name = "Michael", BirthDate = new DateTime(1975, 1, 1).AddHours(11), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(-3)) , DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 48, Country = "Germany" },
                //new BindingItem() { Name = "Sarah", BirthDate = new DateTime(1988, 5, 23), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(-2)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 35, Country = "USA" },
                //new BindingItem() { Name = "Anna", BirthDate = default , ComeToWorldTime = default, DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 28, Country = "UK" },
                //new BindingItem() { Name = "John Doe", BirthDate = new DateTime(1970, 3, 15), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(8)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 52, Country = "Canada" },
                //new BindingItem() { Name = "Linda", BirthDate = new DateTime(1982, 11, 30), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(5)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 41, Country = "Australia" },
                //new BindingItem() { Name = "Thomas", BirthDate = new DateTime(1975, 6, 10) , ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(8)) , DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 48, Country = "Germany" },
                //new BindingItem() { Name = "Alina", BirthDate = new DateTime(1985, 7, 1), 
                //        ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(-6)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 35, Country = "USA" },
                //new BindingItem() { Name = "Malena", BirthDate = new DateTime(1995, 8, 12), 
                //        ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(-24)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 28, Country = "UK" },
                //new BindingItem() { Name = "Jonny", BirthDate = new DateTime(2006, 5, 15), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(18)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 17, Country = "Canada" },
                //new BindingItem() { Name = "Lindi", BirthDate = new DateTime(1982, 11, 30), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(19)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 41, Country = "Australia" },
                //new BindingItem() { Name = "Mr. X", BirthDate = new DateTime(1982, 11, 30), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(22)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 41, Country = "Australia" },

                            new BindingItem() { Name = "Michael", BirthDate = new DateTime(1975, 1, 1).AddHours(1), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(1)) , DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 48, Country = "Germany" },
                new BindingItem() { Name = "Sarah", BirthDate = new DateTime(1988, 5, 23), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(2)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 35, Country = "USA" },
                new BindingItem() { Name = "Anna", BirthDate = default , ComeToWorldTime = default, DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 28, Country = "UK" },
                new BindingItem() { Name = "John Doe", BirthDate = new DateTime(1970, 3, 15), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(3)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 52, Country = "Canada" },
                new BindingItem() { Name = "Linda", BirthDate = new DateTime(1982, 11, 30), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(4)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 41, Country = "Australia" },
                new BindingItem() { Name = "Thomas", BirthDate = new DateTime(1975, 6, 10) , ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(5)) , DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 48, Country = "Germany" },
                new BindingItem() { Name = "Alina", BirthDate = new DateTime(1985, 7, 1),
                        ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(6)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 35, Country = "USA" },
                new BindingItem() { Name = "Malena", BirthDate = new DateTime(1995, 8, 12),
                        ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(7)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 28, Country = "UK" },
                new BindingItem() { Name = "Jonny", BirthDate = new DateTime(2006, 5, 15), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(8)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 17, Country = "Canada" },
                new BindingItem() { Name = "Lindi", BirthDate = new DateTime(1982, 11, 30), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(9)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 41, Country = "Australia" },
                new BindingItem() { Name = "Mr. X", BirthDate = new DateTime(1982, 11, 30), ComeToWorldTime = DateTime.Now.TimeOfDay.Add(TimeSpan.FromHours(10)), DoubleValue = r.Next(-15, 15), Count = this.counter++, Age = 41, Country = "Australia" },
            };

            this.StringArray =
            [
                "First Item X",
                "Second Item X",
                "Third Item X",
                "Fourth Item X",
                "Fifth Item X",
                "Sixth Item X",
                "Seventh Item X",
                "Eighth Item X",
                "Ninth Item X",
                "Tenth Item X"
            ];
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the Current.
        /// </summary>
        public static FakeDataSource Current
        {
            get
            {
                if (current == null)
                {
                    current ??= new FakeDataSource();
                }
                return current;
            }
        }

        /// <summary>
        /// Gets or sets the ItemCollection.
        /// </summary>
        [ObservableProperty]
        public partial List<BindingItem> ItemCollection
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the StringArray.
        /// </summary>
        [ObservableProperty]
        public partial string[] StringArray
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get the data.
        /// </summary>
        /// <returns><![CDATA[IEnumerable<string>]]>.</returns>
        public static IEnumerable<string> GetData()
        {
            return new List<string>
            {
                "Item 1",
                "Item 2",
                "Item 3",
                "Item 4",
                "Item 5",
            };
        }

        /// <summary>
        /// The GetItemCollection.
        /// </summary>
        /// <returns>The <see cref="ICollection"/>.</returns>
        public static ObservableCollection<BindingItem> GetItemCollection()
        {
            return new ObservableCollection<BindingItem>
            {
                new BindingItem() { Name = "Apple", BirthDate = new DateTime(2020, 1, 1), DoubleValue = 1.0, Count = 1, Age = 1, Country = "USA" },
                new BindingItem() { Name = "Banana", BirthDate = new DateTime(2020, 2, 1), DoubleValue = -2.0, Count = 2, Age = 2, Country = "USA" },
                new BindingItem() { Name = "Cherry", BirthDate = new DateTime(2020, 3, 1), DoubleValue = 3.0, Count = 3, Age = 3, Country = "USA" },
                new BindingItem() { Name = "Date", BirthDate = new DateTime(2020, 4, 1), DoubleValue = 4.0, Count = 4, Age = 4, Country = "USA" },
                new BindingItem() { Name = "Elderberry", BirthDate = new DateTime(2020, 5, 1), DoubleValue = 5.0, Count = 5, Age = 5, Country = "USA" }
            };
        }

        /// <summary>
        /// Get the data.
        /// </summary>
        /// <returns><![CDATA[IEnumerable<string>]]>.</returns>
        public static string[] GetStringArray()
        {
            return new string[]
            {
                "Apple", "Banana", "Cherry", "Date", "Elderberry"
            };
        }

        #endregion
    }
}
