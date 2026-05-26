// <copyright file="CreditCardColors.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.Resources
{
    /// <summary>
    /// The CreditCardColors.
    /// </summary>
    public partial class CreditCardColors : ResourceDictionary
    {
        /// <summary>
        /// Defines the current.
        /// </summary>
        private static CreditCardColors? current; // = new CreditCardColors();

        /// <summary>
        /// Gets the current.
        /// </summary>
        /// <value>An CreditCardColors</value>
        public static CreditCardColors Current
        {
            get
            {
                if (current == null)
                {
                    current = new CreditCardColors();
                }
                return current;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreditCardColors"/> class.
        /// </summary>
        public CreditCardColors()
        {
            this.InitializeComponent();
        }
    }
}