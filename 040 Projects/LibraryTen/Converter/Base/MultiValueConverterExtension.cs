// <copyright file="MultiValueConverterExtension.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>


namespace LibraryTen.Converter;

/// <summary>
/// Todo: Rename this to "MultiValueConveter". This is not an Extension, its a Multi Value Converter.
/// </summary>
public class MultiValueConverterExtension : IMarkupExtension<ILibraryMultiValueConverter>
{
    public ILibraryMultiValueConverter ProvideValue(IServiceProvider serviceProvider)
        => (ILibraryMultiValueConverter)this;

    object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider)
        => ((IMarkupExtension<ILibraryMultiValueConverter>)this).ProvideValue(serviceProvider);
}