// <copyright file="EnumPicker1.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen._archive.Controls.EnumPicker
{
    /// <summary>
    /// Strongly typed enum picker (C# usage). XAML should use <see cref="EnumPicker1"/> with EnumType.
    /// </summary>
    /// <typeparam name="TEnum">Enum type.</typeparam>
    public class EnumPicker1<TEnum> : EnumPicker1
        where TEnum : struct, Enum
    {
        public TEnum SelectedValue
        {
            get
            {
                return this.SelectedEnum is TEnum value ? value : default;
            }

            set
            {
                this.EnumType = typeof(TEnum);
                this.SelectedEnum = value;
            }
        }
    }
}
