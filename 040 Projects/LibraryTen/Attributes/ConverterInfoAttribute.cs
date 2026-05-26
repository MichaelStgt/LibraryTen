// <copyright file="ConverterInfoAttribute.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Attributes // Adjust namespace as needed
{
    using System;

    [AttributeUsage(AttributeTargets.Class, Inherited = true)]
    public class ConverterInfoAttribute : Attribute
    {
        public string DisplayName { get; }
        public string Description { get; }

        // You could add more properties here later, like 'IconGlyph' or 'Category'

        public ConverterInfoAttribute(string displayName, string description)
        {
            this.DisplayName = displayName;
            this.Description = description;
        }
    }
}