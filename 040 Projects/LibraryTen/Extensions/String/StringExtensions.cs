// <copyright file="StringExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text;
    using System.Text.RegularExpressions;

    /// <summary>
    /// Defines the <see cref="StringExtensions" />.
    /// </summary>
    [Diagnostics.CodeAnalysis.SuppressMessage("GeneratedRegex", "SYSLIB1045:Convert to 'GeneratedRegexAttribute'.", Justification = "<Resolved>")]
    public static partial class StringExtensions
    {
        /// <summary>
        /// The SanitizeFileName.
        /// </summary>
        /// <param name="input">The input<see cref="string"/>.</param>
        /// <param name="replacement">The replacement<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string SanitizeFileName(this string input, string replacement = "_")
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            var safe = new string(input
                .Select(ch => invalidChars.Contains(ch) ? replacement[0] : ch)
                .ToArray());

            // Collapse multiple replacements (e.g., "__")
            while (safe.Contains(replacement + replacement))
            {
                safe = safe.Replace(replacement + replacement, replacement);
            }

            return safe.Trim();
        }

        public static string InsertSpacesInPascalCase(this string? pascalCaseInput)
        {
            if (string.IsNullOrEmpty(pascalCaseInput))
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < pascalCaseInput.Length; i++)
            {
                if (i > 0 && char.IsUpper(pascalCaseInput[i]))
                {
                    sb.Append(' ');
                }

                sb.Append(pascalCaseInput[i]);
            }

            return sb.ToString();
        }

        /// <summary>
        /// Remove the whitespace.
        /// </summary>
        /// <param name="input">The input.</param>
        /// <returns>A string</returns>
        public static string RemoveWhitespace(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }
            return Regex.Replace(input, @"\s+", string.Empty);
        }

        /// <summary>
        /// Normalizes the brackets.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns>A string</returns>
        public static string NormalizeBrackets(this string value)
        {
            // if (value == null)
            // {
            //    ArgumentNullException.ThrowIfNull(value);
            // }
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }
            else
            {
                int openingBrackets = value?.ToCharArray().Where(lod => lod == '(').Count() ?? 0;
                int closingBrackets = value?.ToCharArray().Where(lod => lod == ')').Count() ?? 0;
                if (openingBrackets > closingBrackets)
                {
                    var x = openingBrackets - closingBrackets;
                    for (int i = 0; i < openingBrackets - closingBrackets; i++)
                    {
                        value += (")");
                    }
                }
                else if (closingBrackets > openingBrackets)
                {
                    throw new Exception("Unmatched closing brackets found.");
                    //var popOver = closingBrackets - openingBrackets;
                    //for (int i = 0; i < closingBrackets - openingBrackets; i++)
                    //{
                    //    value = ("(") + value;
                    //}
                }

                return value ?? string.Empty;
            }
        }

        /// <summary>
        /// Normalizes for invariant.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>A string?</returns>
        public static string? NormalizeForInvariant(this string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var t = value!.Trim();

            // remove spaces and
            // the character \u00A0 is a non - breaking space(NBSP)
            t = t.Replace(" ", string.Empty).Replace("\u00A0", string.Empty);

            var lastDot = t.LastIndexOf('.');
            var lastComma = t.LastIndexOf(',');
            var lastSep = Math.Max(lastDot, lastComma);

            if (lastSep == -1)
            {
                // no decimal/group separators -> just remove stray separators
                return t.Replace(".", string.Empty).Replace(",", string.Empty);
            }

            var sb = new System.Text.StringBuilder(t.Length);
            for (var i = 0; i < t.Length; i++)
            {
                var c = t[i];
                if (c == '.' || c == ',')
                {
                    if (i == lastSep)
                    {
                        // right-most separator is decimal -> normalize to invariant '.'
                        sb.Append('.');
                    }
                    else
                    {
                        // skip grouping separator
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Measure available size.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="desiredFontSize">The availabe width.</param>
        /// <returns>A Size</returns>
        public static Size MeasureAvailableSize(this string text, double desiredFontSize)
        {
            return LibraryTen.Core.TextMeasurer.Instance.MeasureAvailableText(text, desiredFontSize.ConvertTo<float>());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="textSize">The text size.</param>
        /// <param name="attributes">The attributes.</param>
        /// <param name="fontFamily">The font family.</param>
        /// <returns>A Size</returns>
        public static Size Measure(this string text, double textSize, FontAttributes attributes = FontAttributes.None, string? fontFamily = null)
        {
            // float popOver = desiredFontSize.ConvertTo<float>();
            return LibraryTen.Core.TextMeasurer.Instance.MeasureText(text, textSize.ConvertTo<float>(), attributes, fontFamily);
        }

        // Summary:
        //     Measures the size of the specified text with the given attributes.
        //
        // Parameters:
        //   text:
        //     The text to measure.
        //
        //   desiredFontSize:
        //     The size of the text.
        //
        //   attributes:
        //     The font attributes to apply (e.g., bold, italic).
        //
        //   fontFamily:
        //     The font family to use, if any.
        //
        // Returns:
        //     The size of the text as a Microsoft.Maui.Graphics.Size object.
        /// <summary>
        /// 
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="textSize">The text size.</param>
        /// <param name="attributes">The attributes.</param>
        /// <param name="fontFamily">The font family.</param>
        /// <returns>A Size</returns>
        public static Size Measure(this string text, float textSize, FontAttributes attributes = FontAttributes.None, string? fontFamily = null)
        {
            return LibraryTen.Core.TextMeasurer.Instance.MeasureText(text, textSize, attributes, fontFamily);
        }

        //
        // Summary:
        //     Gets the measured size of the text.
        //
        // Parameters:
        //   text:
        //     The text to measure.
        //
        //   textElement:
        //     The text element that defines the text's appearance.
        //
        // Returns:
        //     The size of the text as a Microsoft.Maui.Graphics.Size object.
        /// <summary>
        /// 
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="textElement">The text element.</param>
        /// <returns>A Size</returns>
        public static Size Measure(this string text, LibraryTen.Core.ITextElement textElement)
        {
            return LibraryTen.Core.TextMeasurer.Instance.MeasureText(text, textElement);
        }

        //
        // Summary:
        //     Gets the measured size of the text, wrapping within the available width.
        //
        // Parameters:
        //   text:
        //     The text to measure.
        //
        //   availableWidth:
        //     The available width for the text.
        //
        //   textElement:
        //     The text element that defines the text's appearance.
        //
        // Returns:
        //     The size of the text as a Microsoft.Maui.Graphics.Size object.
        /// <summary>
        /// 
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="availableWidth">The available width.</param>
        /// <param name="textElement">The text element.</param>
        /// <returns>A Microsoft.Maui.Graphics.Size</returns>
        public static Microsoft.Maui.Graphics.Size Measure(this string text, double availableWidth, LibraryTen.Core.ITextElement textElement)
        {
            return LibraryTen.Core.TextMeasurer.Instance.MeasureText(text, availableWidth, textElement);
        }

        //public static Size Measure(this string text, double availableWidth)
        //{
        //    return LibraryTen.Core.TextMeasurer.Instance.MeasureText(text, availableWidth);
        //}

        //public static Size Measure(this string text, double availableWidth, LibraryTen.Core.ITextElement textElement)
        //{
        //    return LibraryTen.Core.TextMeasurer.Instance.MeasureText(text, availableWidth, textElement);
        //}
        //public static Size Measure(this string text, float desiredFontSize, FontAttributes attributes = FontAttributes.None, string? fontFamily = null)
        //{
        //    return Syncfusion.Maui.Toolkit.Graphics.Internals.TextMeasurer.Instance.MeasureText(text, desiredFontSize, attributes, fontFamily);
        //}

        /// <summary>
        /// The Contains.
        /// </summary>
        /// <param name="source">The current<see cref="string"/>.</param>
        /// <param name="decimalSeparator">The itemCollection<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool IsNumeric(this string source, char decimalSeparator = ' ')
        {
            if (decimalSeparator == ' ')
            {
                decimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator.ToCharArray().FirstOrDefault();
            }

            bool isValid = source.ToCharArray().All(c => char.IsDigit(c) || c == decimalSeparator);
            return isValid;
        }

        /// <summary>
        /// Convert converts to double.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>A double</returns>
        public static double ConvertToDouble(this string value)
        {
            if (value.IsNumeric())
            {
                bool canConvert = double.TryParse(value, out double d);

                // canConvert = double.TryParse(value, out double d);

                if (canConvert)
                {
                    return d;
                }
            }

            return 0.0;
        }

        /// <summary>
        /// Convert converts to number.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>An object?</returns>
        public static object? ConvertToNumber(this string value)
        {
            if (value.IsNumeric())
            {
                bool canConvert = float.TryParse(value, out float f);

                if (canConvert)
                {
                    return f;
                }

                canConvert = decimal.TryParse(value, out decimal dec);

                if (canConvert)
                {
                    return dec;
                }

                canConvert = double.TryParse(value, out double d);

                if (canConvert)
                {
                    return d;
                }

                canConvert = int.TryParse(value, out int i);

                if (canConvert)
                {
                    return i;
                }
            }

            return null;
        }

        #region Constants

        /// <summary>
        /// Regular expression for matching a string that contains only letters.
        /// </summary>
        internal const string CharactersRegex = "^[A-Za-z]+$";

        /// <summary>
        /// Default MIME type for a resource.
        /// </summary>
        private const string DefaultMimeType = "application/octet-stream";

        /// <summary>
        /// Defines the EmailPattern.
        /// This looks like an different approach for an email Regex Pattern.
        /// </summary>
        internal const string EmailPattern = @"(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)";

        /// <summary>
        /// Regular expression for matching a phone number.
        /// </summary>
        internal const string PhoneNumberRegex = @"^[+]?(\d{1,3})?[\s.-]?\(?\d{3}\)?[\s.-]?\d{3}[\s.-]?\d{4}$";

        #endregion Constants

        #region Fields

        /// <summary>
        /// The Abc as string.
        /// </summary>
        public static readonly string Abc = "abcdefghijklmnopqrstuvwxyz";

        /// <summary>
        /// Defines the LineBreak.
        /// </summary>
        public static readonly string LineBreak = "\r\n";

        /// <summary>
        /// Defines the LineSeparator.
        /// </summary>
        public static readonly string[] LineSeparator = [LineBreak];

        /// <summary>
        /// Mapping from file extensions to corresponding MIME types.
        /// </summary>
        private static readonly Dictionary<string, string> FileExtensionsMimes = new Dictionary<string, string>()
        {
            // Text
            { "css", "text/css" },
            { "csv", "text/csv" },
            { "html", "text/html" },
            { "htm", "text/html" },
            { "txt", "text/plain" },

            // Image
            { "jpg", "image/jpeg" },
            { "jpeg", "image/jpeg" },
            { "bmp", "image/bmp" },
            { "png", "image/png" },
            { "gif", "image/gif" },
            { "tiff", "image/tiff" },
            { "tif", "image/tiff" },

            // Audio
            { "mp3", "audio/mpeg" },
            { "wav", "audio/checkBox-wav" },
            { "wma", "audio/checkBox-ms-wma" },

            // Video
            { "mp4", "video/mp4" },
            { "wmv", "video/checkBox-ms-wmv" },

            // Application
            { "pdf", "application/pdf" },
            { "json", "application/json" },
            { "xml", "application/xml" },
            { "zip", "application/zip" },
            { "ogg", "application/ogg" },
            { "js", "application/javascript" },

            // Office
            { "xls", "application/vnd.ms-excel" },
            { "ppt", "application/vnd.ms-powerpoint" },
            { "doc", "application/msword" },
            { "xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
            { "pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation" },
            { "docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
        };

        /// <summary>
        /// The separator.
        /// this is used in the WordCount Function to identify line endings.
        /// </summary>
        private static readonly char[] Separator = [' ', '.', ',', ';', ':', '?', '!'];

        ///// <summary>
        ///// Regular expression for removing comments from HTML.
        ///// </summary>
        //// private static readonly Regex RemoveHtmlCommentsRegex = new Regex("<!--.*?-->", RegexOptions.Singleline);
        // private static readonly Regex RemoveHtmlCommentsRegex = HTMLCommentsRegex();

        ///// <summary>
        ///// Regular expression for removing scripts from HTML.
        ///// </summary>
        //// private static readonly Regex RemoveHtmlScriptsRegex = new Regex("(?s)<script.*?(/>|</script>)", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        // private static readonly Regex RemoveHtmlScriptsRegex = HTMLScriptRegex();

        // <summary>
        // Regular expression for removing styles from HTML.
        // </summary>
        // private static readonly Regex RemoveHtmlStylesRegex = new Regex("(?s)<style.*?(/>|</style>)", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        // private static readonly Regex RemoveHtmlStylesRegex = HTMLStyleRegex();

        #endregion Fields

        #region Methods

        /// <summary>
        /// The DecimalDigits.
        /// </summary>
        /// <param name="n">The n<see cref="decimal"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int DecimalDigits(this decimal n)
        {
            return n.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    .SkipWhile(c => c != '.')
                    .Skip(1)
                    .Count();
        }

        /// <summary>
        /// The IsDeletion.
        /// </summary>
        /// <param name="e">The e<see cref="TextChangedEventArgs"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool IsDeletion(this TextChangedEventArgs e)
        {
            return !string.IsNullOrEmpty(e.OldTextValue) && e.OldTextValue.Length > e.NewTextValue.Length;
        }

        /// <summary>
        /// The Contains.
        /// </summary>
        /// <param name="source">The current<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static string Join(this IEnumerable<char> source)
        {
            IEnumerable<string> values = from val in source.OfType<object>()
                                         select val.ToString();
            return string.Join(string.Empty, values);
        }

        /// <summary>
        /// The CamelToWords.
        /// </summary>
        /// <param name="source">The source<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string CamelToWords(this string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return source;
            }

            // return Regex.Replace(source, "(\\B[A-Z])", " $1");
            return CamelToWordsRegex().Replace(source, " $1");
        }

        /// <summary>
        /// The CapitalizeFirstLetter.
        /// </summary>
        /// <param name="source">The s<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string CapitalizeFirstLetter(this string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return source;
            }

            if (source.Length == 1)
            {
                return source.ToUpper();
            }

            // return source.Remove(1).ToUpper() + source.Substring(1);
            return string.Concat(source[..1].ToUpper(), source.AsSpan(1));
        }

        /// <summary>
        /// Returns a string with HTML comments, scripts, styles, and tags removed.
        /// </summary>
        /// <param name="htmlString">HTML string.</param>
        /// <returns>Decoded HTML string.</returns>
        public static string DecodeHtml(this string htmlString)
        {
            //if (htmlString == null)
            //{
            //    return null;
            //}
            ArgumentNullException.ThrowIfNull(htmlString);
            var ret = htmlString.FixHtml();

            // Remove html tags
            // ret = new Regex(RemoveHtmlTagsRegex).Replace(ret, string.Empty);
            ret = HTMLTagsRegex().Replace(ret, string.Empty);

            return WebUtility.HtmlDecode(ret);
        }

        /// <summary>
        /// Checks if a string ends with another string, ignoring case.
        /// </summary>
        /// <param name="str">The str<see cref="string"/>.</param>
        /// <param name="a">The a<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool EndsWithIgnoreCase(this string str, string a)
        {
            return str.EndsWith(a, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// The CapitalizeFirstLetter.
        /// </summary>
        /// <param name="charcater">The char<see cref="char"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string EqualsFirstLetter(this char charcater)
        {
            return charcater.ToString().ToUpper();
        }

        /// <summary>
        /// The EqualsFirstLetter.
        /// </summary>
        /// <param name="value">The s<see cref="string"/>.</param>
        /// <param name="compareTo">The s<see cref="string"/>.</param>
        /// <param name="comparision">The s<see cref="StringComparison"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static bool EqualsFirstLetter(this char value, string compareTo, StringComparison comparision = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(value.ToString()) || string.IsNullOrEmpty(compareTo))
            {
                return false;
            }

            return string.Equals(value.ToString(), compareTo[0].ToString(), comparision);
        }

        /// <summary>
        /// The EqualsFirstLetter.
        /// </summary>
        /// <param name="value">The s<see cref="string"/>.</param>
        /// <param name="compareTo">The s<see cref="string"/>.</param>
        /// <param name="comparision">The s<see cref="StringComparison"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static bool EqualsFirstLetter(this string value, char compareTo, StringComparison comparision = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(compareTo.ToString()))
            {
                return false;
            }

            return string.Equals(value[0].ToString(), compareTo.ToString(), comparision);
        }

        /// <summary>
        /// The EqualsFirstLetter.
        /// </summary>
        /// <param name="value">The s<see cref="string"/>.</param>
        /// <param name="compareTo">The s<see cref="string"/>.</param>
        /// <param name="comparision">The s<see cref="StringComparison"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static bool EqualsFirstLetter(this string value, string compareTo, StringComparison comparision = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(compareTo))
            {
                return false;
            }

            return string.Equals(value[0].ToString(), compareTo[0].ToString(), comparision);
        }

        /// <summary>
        /// Returns a string with HTML comments, scripts, and styles removed.
        /// </summary>
        /// <param name="htmlString">HTML string to fix.</param>
        /// <returns>Fixed HTML string.</returns>
        public static string FixHtml(this string htmlString)
        {
            // Remove comments
            // var withoutComments = RemoveHtmlCommentsRegex.Replace(htmlString, string.Empty);
            var withoutComments = HTMLCommentsRegex().Replace(htmlString, string.Empty);

            // Remove scripts
            // var withoutScripts = RemoveHtmlScriptsRegex.Replace(withoutComments, string.Empty);
            var withoutScripts = HTMLScriptRegex().Replace(withoutComments, string.Empty);

            // Remove styles
            // var withoutStyles = RemoveHtmlStylesRegex.Replace(withoutScripts, string.Empty);
            var withoutStyles = HTMLStyleRegex().Replace(withoutScripts, string.Empty);

            return withoutStyles;
        }

        /// <summary>
        /// Formats the string according to the specified mask.
        /// </summary>
        /// <code>
        /// var s = "aaaaaaaabbbbccccddddeeeeeeeeeeee".FormatWithMask("Hello ########-#A###-####-####-############ Oww");
        /// s.ShouldEqual("Hello aaaaaaaa-bAbbb-cccc-dddd-eeeeeeeeeeee Oww");
        ///
        /// var s = "abc".FormatWithMask("###-#");
        /// s.ShouldEqual("abc-");
        /// var s = "".FormatWithMask("Hello ########-#A###-####-####-############ Oww");
        /// s.ShouldEqual("");
        /// </code>
        /// <param name="input">The input string.</param>
        /// <param name="mask">The mask for formatting. Like "A##-##-T-###Z".</param>
        /// <returns>The formatted string.</returns>
        public static string FormatWithMask(this string input, string mask)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            // if (input.IsNullOrEmpty())
            // {
            //    return input;
            // }

            const string uppercaseCharacters = "^[A-Z]+$";
            const string lowercaseCharacters = "^[a-z]+$";

            var output = string.Empty;
            var index = 0;
            foreach (char m in mask)
            {
                if (m == '#')
                {
                    if (index < input.Length)
                    {
                        output += input[index];
                        index++;
                    }
                }
                else if (Regex.IsMatch(m.ToString(), uppercaseCharacters))
                {
                    output += input[index].ToString().ToUpper();
                    index++;
                }
                else if (Regex.IsMatch(m.ToString(), lowercaseCharacters))
                {
                    output += input[index].ToString().ToLower();
                    index++;
                }
                else
                {
                    output += m;
                }
            }

            return output;
        }

        /// <summary>
        /// The GetFullWords.
        /// </summary>
        /// <param name="source">The input<see cref="string"/>.</param>
        /// <param name="length">The length<see cref="int"/>.</param>
        /// <param name="addSuffix">The addSuffix<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string GetFullWords(this string source, int length, string addSuffix = "")
        {
            if (string.IsNullOrEmpty(source))
            {
                return "Invalid string";
            }

            if (source.Length <= length)
            {
                return source;
            }

            string[] words = source.Split(' ');
            string result = string.Empty;

            for (int i = 0; result.Length < length; i++)
            {
                if (!string.IsNullOrEmpty(result))
                {
                    result += " ";
                }

                result += words[i];
            }

            return result + addSuffix;
        }

        /// <summary>
        /// Returns the MIME type associated to a file Path (based on its extension).
        /// </summary>
        /// <param name="path">The Path to the file.</param>
        /// <returns>The MIME type if found, else a default one.</returns>
        public static string GetMimeType(this string path)
        {
            var ext = Path.GetExtension(path);

            if (!string.IsNullOrEmpty(ext))
            {
                ext = ext.TrimStart('.');

                if (FileExtensionsMimes.TryGetValue(ext, out _))
                {
                    return FileExtensionsMimes[ext];
                }

                // if (FileExtensionsMimes.ContainsKey(ext))
                // {
                //    return FileExtensionsMimes[ext];
                // }
            }

            return DefaultMimeType;
        }

        /// <summary>
        /// The Hash tags.
        /// </summary>
        /// <param name="s">The s<see cref="string"/>.</param>
        /// <returns>The a HashSet of strings.</returns>
        public static HashSet<string> Hashtags(this string s)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                return new HashSet<string>();
            }

            const string pattern = @"#(\w*[0-9a-zA-Z]+\w*[0-9a-zA-Z])";
            var results = new HashSet<string>();
            foreach (Match m in Regex.Matches(s, pattern).Cast<Match>())
            {
                results.Add(m.Value.ToLowerInvariant());
            }

            return results;
        }

        /// <summary>
        /// The HasValue.
        /// </summary>
        /// <param name="s">The s<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool HasValue(this string s)
        {
            return !string.IsNullOrWhiteSpace(s);
        }

        /// <summary>
        /// The Head.
        /// </summary>
        /// <param name="s">The s<see cref="string"/>.</param>
        /// <param name="take">The take<see cref="int"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string Head(this string s, int take = 20)
        {
            if (s == null)
            {
                return string.Empty;
            }

            // s = s.Trim().Replace("\r", " ").Replace("\n", " ");
            s = s.Trim().Replace('\r', ' ').Replace('\n', ' ');
            if (s.Length <= take)
            {
                return s;
            }

            // return s.Substring(0, take) + ".";
            return string.Concat(s.AsSpan(0, take), ".");
        }

        /// <summary>
        /// Determines whether a string contains only letters.
        /// </summary>
        /// <param name="source">The string to test.</param>
        /// <returns><c>true</c> if the string contains only letters; otherwise, <c>false</c>.</returns>
        public static bool IsCharacterString(this string source)
        {
            return Regex.IsMatch(source, CharactersRegex);
        }

        /// <summary>
        /// Determines whether a string contains only letters.
        /// </summary>
        /// <param name="source">The string to test.</param>
        /// <returns><c>true</c> if the string contains only letters; otherwise, <c>false</c>.</returns>
        [Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0059:Unnecessary assignment of a value", Justification = "<Resolved>")]
        public static bool IsDate(this string source)
        {
            if (!string.IsNullOrEmpty(source))
            {
                return DateTime.TryParse(source, out DateTime dt);
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Determines whether a string is a valid email address.
        /// </summary>
        /// <param name="source">The string to test.</param>
        /// <returns><c>true</c> for a valid email address; otherwise, <c>false</c>.</returns>
        [Obsolete("Use the IsValidEmail extension instead")]
        public static bool IsEmail(this string source)
        {
            // Regular expression for matching an email address.
            const string EmailRegex = "(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|\"(?:[\\x01-\\x08\\x0b\\x0c\\x0e-\\x1f\\x21\\x23-\\x5b\\x5d-\\x7f]|\\\\[\\x01-\\x09\\x0b\\x0c\\x0e-\\x7f])*\")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-z0-9-]*[a-z0-9]:(?:[\\x01-\\x08\\x0b\\x0c\\x0e-\\x1f\\x21-\\x5a\\x53-\\x7f]|\\\\[\\x01-\\x09\\x0b\\x0c\\x0e-\\x7f])+)\\])";
            return Regex.IsMatch(source, EmailRegex);
        }

        /// <summary>
        /// The IsNull.
        /// </summary>
        /// <param name="source">The value<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool IsNull(this string source)
        {
            return source == null;
        }

        /// <summary>
        /// Determines whether a string is a valid phone number.
        /// </summary>
        /// <param name="source">The value<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool IsPhoneNumber(this string source)
        {
            return Regex.IsMatch(source, PhoneNumberRegex);
        }

        /// <summary>
        /// Indicates whether a string is a valid email.
        /// </summary>
        /// <param name="source">The email string that must be validated.</param>
        /// <returns>Returns true if the given string is an email, else false.</returns>
        public static bool IsValidEmail(this string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return false;
            }

            source = source.Trim();

            try
            {
                return Regex.IsMatch(source, @"\A" + EmailPattern + @"\Z", RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        /// <summary>
        /// Returns the left part of this string instance.
        /// </summary>
        /// <param name="source">The source<see cref="string"/>.</param>
        /// <param name="count">Value of characters to return.</param>
        /// <code>
        /// "CoreSystem Library".Left(10)
        /// </code>
        /// <returns>The <see cref="string"/>.</returns>
        public static string Left(this string source, int count)
        {
            // return source.Substring(0, Math.Min(source.Length, count));

            return source[..Math.Min(source.Length, count)];
        }

        /// <summary>
        /// Get the lorem.
        /// </summary>
        /// <param name="target">The target.</param>
        /// <param name="minWords">The min words.</param>
        /// <param name="maxWords">The max words.</param>
        /// <param name="minSentences">The min sentences.</param>
        /// <param name="maxSentences">The max sentences.</param>
        /// <param name="numParagraphs">The num paragraphs.</param>
        /// <returns>A string</returns>
        [Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "<Pending>")]
        public static string GetLorem(this string target, int minWords, int maxWords, int minSentences, int maxSentences, int numParagraphs)
        {
            return LoremIpsum(minWords, maxWords, minSentences, maxSentences, numParagraphs);
        }

        /// <summary>
        /// The LoremIpsum returns and text generated by a random.
        /// </summary>
        /// <param name="minWords">The minWords<see cref="int"/>.</param>
        /// <param name="maxWords">The maxWords<see cref="int"/>.</param>
        /// <param name="minSentences">The minSentences<see cref="int"/>.</param>
        /// <param name="maxSentences">The maxSentences<see cref="int"/>.</param>
        /// <param name="numParagraphs">The numParagraphs<see cref="int"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string LoremIpsum(int minWords = 10, int maxWords = 40, int minSentences = 1, int maxSentences = 3, int numParagraphs = 1)
        {
            var words = new[] { "lorem", "ipsum", "dolor", "sit", "amet", "consetetur", "sadipscing", "elitr", "sed", "diam", "nonumy", "eirmod", "tempor", "invidunt", "ut", "labore", "et", "dolore", "magna", "aliquyam", "erat", "voluptua", "at", "vero", "eos", "accusam", "justo", "duo", "dolores", "ea", "rebum", "stet", "clita", "kasd", "gubergren", "no", "sea", "takimata", "sanctus", "est" };

            var rand = new Random();
            int numSentences = rand.Next(maxSentences - minSentences)
                + minSentences + 1;
            int numWords = rand.Next(maxWords - minWords) + minWords + 1;

            StringBuilder result = new StringBuilder(numWords);

            for (int p = 0; p < numParagraphs; p++)
            {
                if (p != 0)
                {
                    result.Append(Environment.NewLine);
                }

                for (int s = 0; s < numSentences; s++)
                {
                    for (int w = 0; w < numWords; w++)
                    {
                        if (w > 0)
                        {
                            result.Append(' ');
                        }

                        result.Append(words[rand.Next(words.Length)]);
                    }

                    result.Append(". ");
                }
            }

            return result.ToString();
        }

        /// <summary>
        /// The LoremIpsum.
        /// </summary>
        /// <param name="source">The input<see cref="string"/>.</param>
        /// <param name="minWords">The minWords<see cref="int"/>.</param>
        /// <param name="maxWords">The maxWords<see cref="int"/>.</param>
        /// <param name="minSentences">The minSentences<see cref="int"/>.</param>
        /// <param name="maxSentences">The maxSentences<see cref="int"/>.</param>
        /// <param name="numParagraphs">The numParagraphs<see cref="int"/>.</param>
        [Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0059:Unnecessary assignment of a value", Justification = "<Resolved>")]
        public static void LoremIpsum(this string source, int minWords, int maxWords, int minSentences, int maxSentences, int numParagraphs)
        {
            var words = new[] { "lorem", "ipsum", "dolor", "sit", "amet", "consetetur", "sadipscing", "elitr", "sed", "diam", "nonumy", "eirmod", "tempor", "invidunt", "ut", "labore", "et", "dolore", "magna", "aliquyam", "erat", "voluptua", "at", "vero", "eos", "accusam", "justo", "duo", "dolores", "ea", "rebum", "stet", "clita", "kasd", "gubergren", "no", "sea", "takimata", "sanctus", "est" };

            var rand = new Random();
            int numSentences = rand.Next(maxSentences - minSentences)
                + minSentences + 1;
            int numWords = rand.Next(maxWords - minWords) + minWords + 1;

            StringBuilder result = new StringBuilder(numWords);

            for (int p = 0; p < numParagraphs; p++)
            {
                result.Append(Environment.NewLine);
                for (int s = 0; s < numSentences; s++)
                {
                    for (int w = 0; w < numWords; w++)
                    {
                        if (w > 0)
                        {
                            result.Append(' ');
                        }

                        result.Append(words[rand.Next(words.Length)]);
                    }

                    result.Append(". ");
                }
            }

            source += result.ToString();
        }

        /// <summary>
        /// Returns the mid part of this string instance.
        /// </summary>
        /// <param name="input">The input<see cref="string"/>.</param>
        /// <param name="start">Character index to start return the midstring from.</param>
        /// <returns>Substring or EmptyList string when start is outside range.</returns>
        public static string Mid(this string input, int start)
        {
            // return input.Substring(Math.Min(start, input.Length));
            return input[Math.Min(start, input.Length)..];
        }

        /// <summary>
        /// Returns the mid part of this string instance.
        /// </summary>
        /// <param name="input">The input<see cref="string"/>.</param>
        /// <param name="start">Starting character index number.</param>
        /// <param name="count">Value of characters to return.</param>
        /// <returns>Substring or EmptyList string when out of range.</returns>
        public static string Mid(this string input, int start, int count)
        {
            return input.Substring(Math.Min(start, input.Length), Math.Min(count, Math.Max(input.Length - start, 0)));
        }

        /// <summary>
        /// The ParseByCase2.
        /// </summary>
        /// <param name="strInput">The strInput<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string ParseByCase(this string strInput)
        {
            string strOutput = string.Empty;

            for (int intCurrentCharPos = 0; intCurrentCharPos <= strInput.Length - 1; intCurrentCharPos++)
            {
                // Get the current character from the input string
                char chrCurrentInputChar = strInput[intCurrentCharPos];

                char chrPreviousInputChar = chrCurrentInputChar;

                // If this is not the first character in the input string
                if (intCurrentCharPos > 0)
                {
                    chrPreviousInputChar = strInput[intCurrentCharPos - 1];
                }

                if (char.IsUpper(chrCurrentInputChar) == true && char.IsLower(chrPreviousInputChar) == true)
                {
                    strOutput += " ";
                }

                strOutput += chrCurrentInputChar;
            }

            return strOutput;
        }

        /// <summary>
        /// The Quote.
        /// </summary>
        /// <param name="source">The current<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string Quote(this string source)
        {
            StringBuilder sb = new StringBuilder(source.Length);
            sb.Append('"').Append(source).Append('"');
            return sb.ToString();
        }

        /// <summary>
        /// Encloses a string between left and right strings.
        /// If right is not provided, left is used for both sides.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>A string</returns>
        public static string Enclose(this string source, string left, string? right = default)
        {
            StringBuilder sb = new StringBuilder(source.Length);
            sb.Append(left).Append(source).Append(right == default ? left : right);
            return sb.ToString();
        }

        /// <summary>
        /// Remove occurrences of list of displayList from the current string.
        /// </summary>
        /// <param name="source">The TabItemLabel<see cref="string"/>.</param>
        /// <param name="removeStrings">The list of strings to remove.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string Remove(this string source, List<string> removeStrings)
        {
            var result = source.Remove(removeStrings.ToArray());
            return result;
        }

        /// <summary>
        /// Remove occurrences of a string from the current string.
        /// </summary>
        /// <param name="source">The TabItemLabel<see cref="string"/>.</param>
        /// <param name="removeStrings">The removeStrings<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string Remove(this string source, string removeStrings)
        {
            var result = source.Replace(removeStrings, string.Empty);
            return result;
        }

        /// <summary>
        /// Removes occurrences of displayList from the current string.
        /// </summary>
        /// <param name="source">The TabItemLabel<see cref="string"/>.</param>
        /// <param name="removeStrings">The removeStrings<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string Remove(this string source, string[] removeStrings)
        {
            var result = source;
            foreach (var str in removeStrings)
            {
                result = result.Replace(str, string.Empty);
            }

            return result;
        }

        /// <summary>
        /// Remove blank lines or lines with whitespaces from the string.
        /// </summary>
        /// <param name="source">The current<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string RemoveBlankLines(this string source)
        {
            var sourceLines = source.SplitToLines();
            source = string.Empty;
            foreach (var line in sourceLines)
            {
                if (line.Trim()?.Length == 0)
                {
                    continue;
                }

                source += line + LineBreak;
            }

            return source;
        }

        /// <summary>
        /// The RemoveNewLine.
        /// </summary>
        /// <param name="source">The source<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string RemoveNewLine(this string source)
        {
            return source.Replace("\n", string.Empty).Replace("\r", string.Empty);
        }

        /// <summary>
        /// The RemoveNewLineEnd.
        /// </summary>
        /// <param name="source">The source<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string RemoveNewLineEnd(this string source)
        {
            return source.TrimStart('\r', '\n');
        }

        /// <summary>
        /// The RemoveNewLineStart.
        /// </summary>
        /// <param name="source">The source<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string RemoveNewLineStart(this string source)
        {
            return source.TrimStart('\r', '\n');
        }

        /// <summary>
        /// The RemoveNewLineWrapper.
        /// </summary>
        /// <param name="source">The source<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string RemoveNewLineWrapper(this string source)
        {
            return source.Trim('\r', '\n');
        }

        /// <summary>
        /// The RemovePrefix.
        /// </summary>
        /// <param name="s">The s<see cref="string"/>.</param>
        /// <param name="prefix">The prefix<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string RemovePrefix(this string s, string prefix)
        {
            ArgumentNullException.ThrowIfNull(s);

            if (!s.StartsWith(prefix))
            {
                return s;
            }

            var prefixLength = prefix.Length;
            // return s.Substring(prefixLength, s.Length - prefixLength);
            return s[prefixLength..];
        }

        /// <summary>
        /// The ReplaceAtIndex.
        /// </summary>
        /// <param name="source">The text<see cref="string"/>.</param>
        /// <param name="index">The index<see cref="int"/>.</param>
        /// <param name="c">The c<see cref="char"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string ReplaceAtIndex(this string source, int index, char c)
        {
            var stringBuilder = new StringBuilder(source);
            stringBuilder[index] = c;
            return stringBuilder.ToString();
        }

        /// <summary>
        /// Returns the right part of the string instance.
        /// </summary>
        /// <param name="input">The input<see cref="string"/>.</param>
        /// <param name="count">Value of characters to return.</param>
        /// <code>
        /// var left = "CoreSystem Library".Right(10);
        /// </code>
        /// <returns>The <see cref="string"/>.</returns>
        public static string Right(this string input, int count)
        {
            return input.Substring(Math.Max(input.Length - count, 0), Math.Min(count, input.Length));
        }

        /// <summary>
        /// Splits a string that contains line breaks into lines of displayList.
        /// </summary>
        /// <param name="source">The current<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string[] SplitToLines(this string source)
        {
            return source.Split(LineSeparator, StringSplitOptions.None);
        }

        /// <summary>
        /// Checks if a string starts with another string, ignoring case.
        /// </summary>
        /// <param name="str">The str<see cref="string"/>.</param>
        /// <param name="a">The a<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool StartsWithIgnoreCase(this string str, string a)
        {
            return str.StartsWith(a, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Used when we want to completely remove HTML code and not encode it with XML entities.
        /// </summary>
        /// <param name="source">The current<see cref="string"/>.</param>
        /// <returns>Returns the striped string.</returns>
        public static string StripHtml(this string source)
        {
            // Will this simple expression replace all tags???
            var tagsExpression = new Regex("</?.+?>");
            return tagsExpression.Replace(source, " ");
        }

        /// <summary>
        /// The ToBoolean.
        /// </summary>
        /// <param name="source">The value<see cref="bool"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string ToBoolean(this bool source)
        {
            return source.ToString();
        }

        /// <summary>
        /// The ToBoolean.
        /// </summary>
        /// <param name="source">The value<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool ToBoolean(this string source)
        {
            return source.Equals("true", StringComparison.CurrentCultureIgnoreCase);
        }

        /// <summary>
        /// Converts the current string to camel string.
        /// </summary>
        /// <param name="source">The TabItemLabel<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string ToCamel(this string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return string.Empty;
            }

            var result = source[0].ToString().ToUpper();

            for (int i = 1; i < source.Length; i++)
            {
                result += source[i];
            }

            return result;
        }

        /// <summary>
        /// Converts the current string to a decimal or 0.0 if this cannot parse it.
        /// </summary>
        /// <param name="source">The current<see cref="string"/>.</param>
        /// <param name="formatProvider">The defaultValue<see cref="IFormatProvider"/>.</param>
        /// <returns>The <see cref="double"/>.</returns>
        public static decimal ToDecimal(this string source, IFormatProvider? formatProvider = default)
        {
            return Convert.ToDecimal(source, formatProvider);

            // return decimal.TryParse(source, out decimal value) ? value : defaultValue;
        }

        /// <summary>
        /// Converts the current string to double or zero if cannot parse it.
        /// </summary>
        /// <param name="source">The current<see cref="string"/>.</param>
        /// <param name="formatProvider">The defaultValue<see cref="double"/>.</param>
        /// <returns>The <see cref="double"/>.</returns>
        public static double ToDouble(this string source, IFormatProvider? formatProvider = default)
        {
            return Convert.ToDouble(source, formatProvider);
            // return double.TryParse(source, out double value) ? value : defaultValue;
        }

        /// <summary>
        /// The ToFileNameHash.
        /// </summary>
        /// <param name="original">The original<see cref="string"/>.</param>
        /// <param name="maxLength">The maxLength<see cref="int"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string ToFileNameHash(this string original, int maxLength = 20)
        {
            original = original.ToUpper();
            string result = string.Empty;
            for (int i = 0; i < original.Length; i++)
            {
                if (original[i] >= 'A' && original[i] <= 'Z')
                {
                    result += original[i];
                }
                else
                {
                    result += '_';
                }
            }

            if (result.Length > maxLength)
            {
                // result = result.Substring(0, maxLength);
                result = result[..maxLength];
            }

            return result;
        }

        /// <summary>
        /// Returns a string with HTML comments, scripts, styles, and tags removed.
        /// </summary>
        /// <param name="htmlString">HTML string.</param>
        /// <returns>Decoded HTML string.</returns>
        public static string ToHtml(this string htmlString)
        {
            if (string.IsNullOrEmpty(htmlString))
            {
                return "<p></p>";
            }

            if (htmlString.Contains(Environment.NewLine))
            {
                htmlString = htmlString.Replace(Environment.NewLine, "<br>");
            }

            if (htmlString.Contains("&nbsp;"))
            {
                htmlString = htmlString.Replace("&nbsp;", " ");
            }

            if (htmlString.Contains("<p>") || htmlString.Contains("</p>"))
            {
                htmlString = htmlString.Replace("<p>;", string.Empty).Replace("</p>;", string.Empty);
            }

            if (!htmlString.StartsWith("<p")
             || !htmlString.EndsWith("</p>"))
            {
                htmlString = "<p>" + htmlString + "</p>";
            }

            return htmlString;
        }

        /// <summary>
        /// Converts the current string to a decimal or 0.0 if this cannot parse it.
        /// </summary>
        /// <param name="source">The current<see cref="string"/>.</param>
        /// <param name="defaultValue">The defaultValue<see cref="float"/>.</param>
        /// <returns>The <see cref="double"/>.</returns>
        public static float ToFloat(this string source, float defaultValue = 0.0f)
        {
            return float.TryParse(source, out float value) ? value : defaultValue;
        }

        /// <summary>
        /// Converts the current string to integer or zero if cannot parse it.
        /// </summary>
        /// <param name="source">The current<see cref="string"/>.</param>
        /// <param name="defaultValue">The defaultValue<see cref="int"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int ToInteger(this string source, int defaultValue = 0)
        {
            throw new NotImplementedException("Use Convert.ToIntxx(string?) instead of this");
            // return Convert.ToInt32(source);
            // return int.TryParse(source, out int value) ? value : defaultValue;
        }

        /// <summary>
        /// Converts the current List of displayList to a string separated by specified symbol (default to ",").
        /// </summary>
        /// <param name="strings">The displayList.</param>
        /// <param name="separator">The separator<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string ToListString(this List<string> strings, string separator = ", ")
        {
            var result = string.Empty;
            for (var i = 0; i < strings.Count; i++)
            {
                result += strings[i];
                if (i < strings.Count - 1)
                {
                    result += separator;
                }
            }

            return result;
        }

        /// <summary>
        /// The ToSecureString.
        /// </summary>
        /// <param name="str">The str<see cref="string"/>.</param>
        /// <returns>The <see cref="System.Security.SecureString"/>.</returns>
        [Obsolete("According to docs.microsoft this Secure string is not really secure!!!")]
        public static System.Security.SecureString ToSecureString(this string str)
        {
            System.Security.SecureString secureString = new System.Security.SecureString();
            foreach (char c in str)
            {
                secureString.AppendChar(c);
            }

            return secureString;
        }

        /// <summary>
        /// The ToStream.
        /// </summary>
        /// <param name="source">The source<see cref="string"/>.</param>
        /// <returns>The <see cref="Stream"/>.</returns>
        public static Stream ToStream(this string source)
        {
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(source);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }

        /// <summary>
        /// The CapitalizeFirstLetter.
        /// </summary>
        /// <param name="character">The char<see cref="char"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string ToUpper(this char character)
        {
            return character.ToString().ToUpper();
        }

        /// <summary>
        /// Truncates a string to the specified length.
        /// </summary>
        /// <param name="source">The string to be truncated.</param>
        /// <param name="length">The maximum length.</param>
        /// <returns>Truncated string.</returns>
        public static string Truncate(this string source, int length)
        {
            return Truncate(source, length, false);
        }

        /// <summary>
        /// Truncates a string to the specified length.
        /// </summary>
        /// <param name="source">The string to be truncated.</param>
        /// <param name="length">The maximum length.</param>
        /// <param name="ellipsis"><c>true</c> to add ellipsis to the truncated text; otherwise, <c>false</c>.</param>
        /// <returns>Truncated string.</returns>
        public static string Truncate(this string source, int length, bool ellipsis)
        {
            if (!string.IsNullOrEmpty(source))
            {
                source = source.Trim();
                if (source.Length > length)
                {
                    if (ellipsis)
                    {
                        // return source.Substring(0, length) + ".";
                        return source[..length] + ".";
                    }

                    // return source.Substring(0, length);
                    return source[..length];
                }
            }

            return source ?? string.Empty;
        }

        /// <summary>
        /// The WordCount.
        /// </summary>
        /// <param name="source">The str<see cref="string"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int WordCount(this string source)
        {
            var words = source.Split(
                Separator,
                StringSplitOptions.RemoveEmptyEntries);

            return words.Length;
        }

        /// <summary>
        /// Camels the to words regex.
        /// </summary>
        /// <returns>A Regex.</returns>
        [GeneratedRegex("(\\B[A-Z])")]
        private static partial Regex CamelToWordsRegex();

        /// <summary>
        /// HS the t m TitleLabel style regex.
        /// </summary>
        /// <returns>A Regex.</returns>
        [GeneratedRegex("(?s)<style.*?(/>|</style>)", RegexOptions.IgnoreCase | RegexOptions.Singleline, "de-DE")]
        private static partial Regex HTMLStyleRegex();

        /// <summary>
        /// HS the t m TitleLabel script regex.
        /// </summary>
        /// <returns>A Regex.</returns>
        [GeneratedRegex("(?s)<script.*?(/>|</script>)", RegexOptions.IgnoreCase | RegexOptions.Singleline, "de-DE")]
        private static partial Regex HTMLScriptRegex();

        /// <summary>
        /// HS the t m TitleLabel comments regex.
        /// </summary>
        /// <returns>A Regex.</returns>
        [GeneratedRegex("<!--.*?-->", RegexOptions.Singleline)]
        private static partial Regex HTMLCommentsRegex();

        ///// <summary>
        ///// Regular expression of HTML tags to remove.
        ///// </summary>
        // private const string RemoveHtmlTagsRegex = @"(?></?\w+)(?>(?:[^>'""]+|'[^']*'|""[^""]*"")*)>";

        /// <summary>
        /// HS the t m TitleLabel tags regex.
        /// </summary>
        /// <returns>A Regex.</returns>
        [GeneratedRegex("(?></?\\w+)(?>(?:[^>'\"]+|'[^']*'|\"[^\"]*\")*)>")]
        private static partial Regex HTMLTagsRegex();

        /// <summary>
        /// Split by upper case.
        /// </summary>
        public static void SplitByUpperCase()
        {

        }

        /// <summary>
        /// Splits a camel-case or PascalCase string into words when uppercase characters indicate word boundaries.
        /// </summary>
        /// <param name="source">The input string to split.</param>
        /// <returns>An array of words. Returns an empty array when input is null or empty.</returns>
        public static string[] SplitByUpperCase(this string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return Array.Empty<string>();
            }

            var parts = new List<string>();
            int segmentStart = 0;

            for (int i = 1; i < source.Length; i++)
            {
                char current = source[i];
                if (!char.IsUpper(current))
                {
                    continue;
                }

                char previous = source[i - 1];
                char next = (i + 1) < source.Length ? source[i + 1] : '\0';

                // Split when:
                // - current is uppercase and previous is lowercase (e.g., "helloWorld" -> split before 'W')
                // - OR previous is uppercase but next is lowercase (end of an acronym, e.g., "XMLHttp" -> split before 'H')
                if (char.IsLower(previous) || (char.IsUpper(previous) && next != '\0' && char.IsLower(next)))
                {
                    parts.Add(source[segmentStart..i]);
                    segmentStart = i;
                }
            }

            // Add the final segment
            parts.Add(source[segmentStart..]);

            return parts.ToArray();
        }

        /// <summary>
        /// Splits a camel-case or PascalCase string into words (using the existing SplitByUpperCase)
        /// and returns the words joined into a single string using the provided separator.
        /// </summary>
        /// <param name="source">The input string to split.</param>
        /// <param name="separator">The separator used to join the resulting words. Defaults to a single space.</param>
        /// <returns>A single string with parts joined by <paramref name="separator"/>. Returns empty string when input is null or empty.</returns>
        public static string SplitByUpperCaseToString(this string source, string separator = " ")
        {
            if (string.IsNullOrEmpty(source))
            {
                return string.Empty;
            }

            var parts = source.SplitByUpperCase();
            return string.Join(separator, parts);
        }
        #endregion
    }
}