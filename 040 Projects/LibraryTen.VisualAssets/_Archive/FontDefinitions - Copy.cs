// <copyright file="FontDefinitions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.Resources
{
    using System.Diagnostics;
    using static Java.Util.Jar.Attributes;

    /// <summary>
    /// The font definitions.
    /// </summary>
    public static class FontDefinitions
    {
        public static MauiAppBuilder AddMaterialSymbolFonts(this MauiAppBuilder builder, string name, string? alias = default, string[]? fontWeight = default)
        {

            builder.ConfigureFonts(fonts =>
            {
                if (!string.IsNullOrEmpty(name) && fontWeight?.Length != 0)
                {
                    Debug.WriteLine("Copy the generated code to your FontDefinitions file to add the {name} Font:");
                    for (int x = 0; x < fontWeight?.Length; x++)
                    {
                        string filename = $"{name}{fontWeight[x]}.ttf";
                        string aliasName = alias == default ? name : alias;
                        string fontAlias = $"{aliasName}{fontWeight[x]}FontFamily";
                        fonts.AddFont(filename, fontAlias);

                        // Debug.WriteLine(filename);
                        Debug.WriteLine($"public static string {aliasName}{fontWeight[x]}FontFamily => nameof({aliasName}{fontWeight[x]}Family);");
                        // fonts.AddFont(names[i], fontWeight[i]);
                    }


                }

                fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedBoldFileName, FontDefinitions.MaterialSymbolsOutlinedBoldFontFamily);
                //fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedExtraLightFileName, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
                //fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedLightFileName, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
                //fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedMediumFileName, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
                //fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedRegularFileName, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
                //fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedSemiBoldFileName, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
                //fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedThinFileName, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
            });

            return builder;
        }

        public static MauiAppBuilder AddMaterialSymbolFonts(this MauiAppBuilder builder, string[]? names, string[]? aliasNames, string[]? fontWeight)
        {

            builder.ConfigureFonts(fonts =>
            {
                if (names?.Length != 0 && fontWeight?.Length != 0)
                {
                    for (int i = 0; i < names?.Length; i++)
                    {
                        for (int x = 0; x < fontWeight?.Length; x++)
                        {
                            //string filename = $"{names[i]}{fontWeight[x]}.ttf";
                            //Debug.WriteLine("Copy the generated code to your FontDefinitions file:");
                            //Debug.WriteLine(filename);
                            //// fonts.AddFont(names[i], fontWeight[i]);

                            string filename = $"{names[i]}{fontWeight[x]}.ttf";
                            string aliasName = aliasNames[i] == default ? names[i] : aliasNames[i];
                            string fontAlias = $"{aliasName}{fontWeight[x]}FontFamily";
                            fonts.AddFont(filename, fontAlias);

                            // Debug.WriteLine(filename);
                            Debug.WriteLine($"public static string {aliasName}{fontWeight[x]}FontFamily => nameof({aliasName}{fontWeight[x]}Family);");
                        }

                    }
                }

                fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedBoldFileName, FontDefinitions.MaterialSymbolsOutlinedBoldFontFamily);
                //fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedExtraLightFileName, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
                //fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedLightFileName, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
                //fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedMediumFileName, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
                //fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedRegularFileName, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
                //fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedSemiBoldFileName, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
                //fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedThinFileName, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
            });

            return builder;
        }

        // fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedBoldFontFamily, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
        // fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedExtraLightFontFamily, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
        // fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedLightFontFamily, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
        // fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedMediumFontFamily, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
        // fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
        // fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedSemiBoldFontFamily, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);
        // fonts.AddFont(FontDefinitions.MaterialSymbolsOutlinedThinFontFamily, FontDefinitions.MaterialSymbolsOutlinedRegularFontFamily);

        #region Material Symbols
        #region Outlined

        public const string MaterialSymbolsOutlinedBoldFileName = "MaterialSymbolsOutlinedBold.ttf";
        public const string MaterialSymbolsOutlinedExtraLightFileName = "MaterialSymbolsOutlinedExtraLight.ttf";
        public const string MaterialSymbolsOutlinedLightFileName = "MaterialSymbolsOutlinedLight.ttf";
        public const string MaterialSymbolsOutlinedMediumFileName = "MaterialSymbolsOutlinedMedium.ttf";
        public const string MaterialSymbolsOutlinedRegularFileName = "MaterialSymbolsOutlinedRegular.ttf";
        public const string MaterialSymbolsOutlinedSemiBoldFileName = "MaterialSymbolsOutlinedSemiBold.ttf";
        public const string MaterialSymbolsOutlinedThinFileName = "MaterialSymbolsOutlinedThin.ttf";

        public static string MaterialSymbolsOutlinedBoldFontFamily => nameof(MaterialSymbolsOutlinedBoldFontFamily);
        public static string MaterialSymbolsOutlinedExtraLightFontFamily => nameof(MaterialSymbolsOutlinedExtraLightFontFamily);
        public static string MaterialSymbolsOutlinedLightFontFamily => nameof(MaterialSymbolsOutlinedLightFontFamily);
        public static string MaterialSymbolsOutlinedMediumFontFamily => nameof(MaterialSymbolsOutlinedMediumFontFamily);
        public static string MaterialSymbolsOutlinedRegularFontFamily => nameof(MaterialSymbolsOutlinedRegularFontFamily);
        public static string MaterialSymbolsOutlinedSemiBoldFontFamily => nameof(MaterialSymbolsOutlinedSemiBoldFontFamily);
        public static string MaterialSymbolsOutlinedThinFontFamily => nameof(MaterialSymbolsOutlinedThinFontFamily);
        #endregion
        #endregion

        #region Constants

        /// <summary>
        /// The default black file name.
        /// </summary>
        public const string DefaultBlackFileName = "RobotoBlack.ttf";

        /// <summary>
        /// The default black font family.
        /// </summary>
        public const string DefaultBlackFontFamily = "DefaultBlackFont";

        /// <summary>
        /// The default bold file name.
        /// </summary>
        public const string DefaultBoldFileName = "RobotoBold.ttf";

        /// <summary>
        /// The default bold font family.
        /// </summary>
        public const string DefaultBoldFontFamily = "DefaultBoldFont";

        /// <summary>
        /// The default bold file name.
        /// </summary>
        public const string DefaultExtraBoldFileName = "RobotoExtraBold.ttf";

        /// <summary>
        /// The default bold font family.
        /// </summary>
        public const string DefaultExtraBoldFontFamily = "DefaultExtraBoldFont";

        /// <summary>
        /// The default medium file name.
        /// </summary>
        public const string DefaultMediumFileName = "RobotoMedium.ttf";

        /// <summary>
        /// The default medium font family.
        /// </summary>
        public const string DefaultMediumFontFamily = "DefaultMediumFont";

        /// <summary>
        /// The default mono medium file name.
        /// </summary>
        public const string DefaultMonoBoldFileName = "RobotoMonoBold.ttf";

        /// <summary>
        /// The default mono medium font family.
        /// </summary>
        public const string DefaultMonoBoldFontFamily = "RobotoMonoBold";

        /// <summary>
        /// The default mono medium file name.
        /// </summary>
        public const string DefaultMonoMediumFileName = "RobotoMonoMedium.ttf";

        /// <summary>
        /// The default mono medium font family.
        /// </summary>
        public const string DefaultMonoMediumFontFamily = "RobotoMonoMedium";

        /// <summary>
        /// The default mono regular file name.
        /// </summary>
        public const string DefaultMonoRegularFileName = "RobotoMonoRegular.ttf";

        /// <summary>
        /// The default mono regular font family.
        /// </summary>
        public const string DefaultMonoRegularFontFamily = "RobotoMonoRegular";

        /// <summary>
        /// The default regular file name.
        /// </summary>
        public const string DefaultRegularFileName = "RobotoRegular.ttf";

        /// <summary>
        /// The default regular font family.
        /// </summary>
        public const string DefaultRegularFontFamily = "DefaultRegularFont";

        #endregion

        #region Properties

        ///// <summary>
        ///// Gets the FluentSystemIconsRegularFileName.
        ///// </summary>
        // public static string FluentSystemIconsRegularFileName => FluentUI.FileName;

        ///// <summary>
        ///// Gets the FluentSystemIconsRegularFontFamily.
        ///// </summary>
        // public static string FluentSystemIconsRegularFontFamily => FluentUI.FontFamily;

        /// <summary>
        /// Gets the MaterialDesignIconsFileName.
        /// </summary>
        public static string MaterialDesignIconsFileName => MaterialDesignIcons.FileName;

        /// <summary>
        /// Gets the material design icons font family.
        /// </summary>
        public static string MaterialDesignIconsFontFamily => MaterialDesignIcons.FontFamily;

        #endregion
    }
}
