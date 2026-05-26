// <copyright file="ApplicationColors.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.Resources
{
    /// <summary>
    /// The ApplicationColors.
    /// </summary>
    public partial class ApplicationColors : ResourceDictionary
    {
        /// <summary>
        /// Defines the current.
        /// </summary>
        private static ApplicationColors? current; // = new ApplicationColors();

        /// <summary>
        /// Gets the current.
        /// </summary>
        /// <value>An ApplicationColors</value>
        public static ApplicationColors Current
        {
            get
            {
                if (current == null)
                {
                    current = new ApplicationColors();
                }
                return current;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationColors"/> class.
        /// </summary>
        public ApplicationColors()
        {
            this.InitializeComponent();
        }
    }
}