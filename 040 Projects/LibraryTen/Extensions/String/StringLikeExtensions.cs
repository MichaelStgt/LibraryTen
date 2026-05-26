// <copyright file="StringLikeExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Defines the <see cref="StringExtensions" />.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1108:Block statements should not contain embedded comments", Justification = "<Resolved>")]
    public static partial class StringExtensions
    {
        #region Methods

        /// <summary>
        /// Performs equality checking using behavior similar to that of SQL's LIKE.
        /// </summary>
        /// <param name="s">The string to check for equality.</param>
        /// <param name="match">The mask to check the string against.</param>
        /// <param name="caseInsensitive">True if the check should be case insensitive.</param>
        /// <returns>Returns true if the string matches the mask.</returns>
        /// <remarks>
        /// All matches are case-insensitive in the invariant culture.
        /// % acts as a multi-character wildcard.
        /// * acts as a multi-character wildcard.
        /// _ acts as a single-character wildcard.
        /// Backslash acts as an escape character.  It needs to be doubled if you wish to
        /// check for an actual backslash.
        /// [abc] searches for multiple characters.
        /// [^abc] matches any character that is not a,ContentBorder or c
        /// [a-c] matches a, ContentBorder or c
        /// Published on CodeProject:
        /// https://www.codeproject.com/Tips/608266/A-Csharp-LIKE-implementation-that-mimics-SQL-LIKE.
        /// </remarks>
        public static bool IsLike(this string s, string match, bool caseInsensitive = true)
        {
            // Nothing matches a null mask or null input string
            if (match == null || s == null)
            {
                return false;
            }

            // Null displayList are treated as EmptyList and get checked against the mask.
            // If checking is case-insensitive we convert to uppercase to facilitate this.
            if (caseInsensitive)
            {
                s = s.ToUpperInvariant();
                match = match.ToUpperInvariant();
            }

            // Keeps track of our position in the primary string - s.
            int j = 0;

            // Used to keep track of multi-character wildcard.
            bool matchanymulti = false;

            // Used to keep track of multiple possibility character masks.
            string? multicharmask = null;
            bool inversemulticharmask = false;
            for (int i = 0; i < match.Length; i++)
            {
                // If this is the last character of the mask and its a % or * we are done
                if (i == match.Length - 1 && (match[i] == '%' || match[i] == '*'))
                {
                    return true;
                }

                // A direct character match allows us to proceed.
                var charcheck = true;

                // Backslash acts as an escape character.  If we encounter it, proceed
                // to the next character.
                if (match[i] == '\\')
                {
                    i++;
                    if (i == match.Length)
                    {
                        i--;
                    }
                }
                else
                {
                    // If this is a wildcard mask we flag it and proceed with the next character
                    // in the mask.
                    if (match[i] == '%' || match[i] == '*')
                    {
                        matchanymulti = true;
                        continue;
                    }

                    // If this is a single character wildcard advance one character.
                    if (match[i] == '_')
                    {
                        // If there is no character to advance we did not find a match.
                        if (j == s.Length)
                        {
                            return false;
                        }

                        j++;
                        continue;
                    }

                    if (match[i] == '[')
                    {
                        var endbracketidx = match.IndexOf(']', i);

                        // Get the characters to check for.
                        multicharmask = match.Substring(i + 1, endbracketidx - i - 1);

                        // Check for inversed masks
                        inversemulticharmask = multicharmask.StartsWith("^");

                        // Remove the inversed mask character
                        if (inversemulticharmask)
                        {
                            multicharmask = multicharmask.Remove(0, 1);
                        }

                        // Unescape \^ to ^
                        multicharmask = multicharmask.Replace("\\^", "^");

                        // Prevent direct character checking of the next mask character
                        // and advance to the next mask character.
                        charcheck = false;
                        i = endbracketidx;

                        // Detect and expand character ranges
                        if (multicharmask.Length == 3 && multicharmask[1] == '-')
                        {
                            var newmask = string.Empty;
                            var first = multicharmask[0];
                            var last = multicharmask[2];
                            if (last < first)
                            {
                                first = last;
                                last = multicharmask[0];
                            }

                            var c = first;
                            while (c <= last)
                            {
                                newmask += c;
                                c++;
                            }

                            multicharmask = newmask;
                        }

                        // If the mask is invalid we cannot find a mask for it.
                        if (endbracketidx == -1)
                        {
                            return false;
                        }
                    }
                }

                // Keep track of match finding for this character of the mask.
                var matched = false;
                while (j < s.Length)
                {
                    // This character matches, move on.
                    if (charcheck && s[j] == match[i])
                    {
                        j++;
                        matched = true;
                        break;
                    }

                    // If we need to check for multiple characters to do.
                    if (multicharmask != null)
                    {
                        var ismatch = multicharmask.Contains(s[j]);

                        // If this was an inverted mask and we match fail the check for this string.
                        // If this was not an inverted mask check and we did not match fail for this string.
                        if ((inversemulticharmask && ismatch) ||
                            (!inversemulticharmask && !ismatch))
                        {
                            // If we have a wildcard preceding us we ignore this failure
                            // and continue checking.
                            if (matchanymulti)
                            {
                                j++;
                                continue;
                            }

                            return false;
                        }

                        j++;
                        matched = true;

                        // Consume our mask.
                        multicharmask = null;
                        break;
                    }

                    // We are in an multiple any-character mask, proceed to the next character.
                    if (matchanymulti)
                    {
                        j++;
                        continue;
                    }

                    break;
                }

                // We've found a match - proceed.
                if (matched)
                {
                    matchanymulti = false;
                    continue;
                }

                // If no match our mask fails
                return false;
            }

            // Some characters are left - our mask check fails.
            if (j < s.Length)
            {
                return false;
            }

            // We've processed everything - this is a match.
            return true;
        }

        /// <summary>
        /// The Like.
        /// </summary>
        /// <param name="value">The value<see cref="string"/>.</param>
        /// <param name="pattern">The pattern<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool LikeOrEmpty(this string value, string pattern)
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(pattern))
            {
                return true;
            }

            bool valid = true;
            string[] words = pattern.Split('*');
            int counter = words.Length;

            for (int i = 0; i < counter; i++)
            {
                // valid = valid && value.StartsWith(words[i]);
                valid = valid && value.Contains(words[i]);
                // value = value.Substring(words[i].Length);
            }

            return valid;
        }

        public static bool ContainsWords(this string value, string pattern, StringComparison comparisonType = StringComparison.Ordinal, bool includeNullOrEmpty = false)
        {
            if (!includeNullOrEmpty && (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(pattern)))
            {
                return false;
            }
            else if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(pattern))
            {
                return true;
            }

            bool valid = true;
            string[] words = pattern.Split(" ");
            int counter = words.Length;

            for (int i = 0; i < counter; i++)
            {
                // valid = valid && value.StartsWith(words[i]);
                valid = valid && value.Contains(words[i], comparisonType);
                // value = value.Substring(words[i].Length);
            }

            return valid;
        }

        /// <summary>
        /// The Like.
        /// </summary>
        /// <param name="value">The value<see cref="string"/>.</param>
        /// <param name="pattern">The pattern<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool Like(this string value, string pattern)
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(pattern))
            {
                return false;
            }

            bool valid = true;
            string[] words = pattern.Split('*');
            int counter = words.Length;

            for (int i = 0; i < counter; i++)
            {
                // valid = valid && value.StartsWith(words[i]);
                valid = valid && value.Contains(words[i]);
                // value = value.Substring(words[i].Length);
            }

            return valid;
        }

        /// <summary>
        /// The Test.
        /// </summary>
        public static void Test()
        {
            List<string> testStrings = new List<string>();
            testStrings.Add("DIOM2816X14M");
            testStrings.Add("ABCDIOM2816X14M");

            testStrings.Add("SJ2-35954A-SMT-TR");
            testStrings.Add("SJ235954ASMTTR");
            testStrings.Add("SOIC127P700X230-16M");
            testStrings.Add("SQFP50P1200X1200X170-64M");

            var query1 = from test in testStrings
                         where test.IsLike("DIOM*")
                         select test;

            System.Diagnostics.Debug.WriteLine(query1.FirstOrDefault());

            var query2 = from test in testStrings
                         where test.IsLike("SJ*TR")
                         select test;

            System.Diagnostics.Debug.WriteLine(query2.FirstOrDefault());

            var query3 = from test in testStrings
                         where test.IsLike("SOIC127*16*")
                         select test;
            System.Diagnostics.Debug.WriteLine(query3.FirstOrDefault());

            var query4 = from test in testStrings
                         where test.IsLike("SQFP50P*64*")
                         select test;

            System.Diagnostics.Debug.WriteLine(query4.FirstOrDefault());

            var query5 = from test in testStrings
                         where test.IsLike("*DIOM*X*")
                         select test;

            System.Diagnostics.Debug.WriteLine(query5.FirstOrDefault());

            var query6 = from test in testStrings
                         where test.IsLike("DIOM_*")
                         select test;

            System.Diagnostics.Debug.WriteLine(query6.FirstOrDefault());

            var query7 = from test in testStrings
                         where test.IsLike("DIOM[2]*")
                         select test;

            System.Diagnostics.Debug.WriteLine(query7.FirstOrDefault());

            Action<string, bool> check = (s, b) =>
            {
                if (!b)
                {
                    System.Diagnostics.Debug.WriteLine(string.Format("{0} did NOT match inside {1}", s, b));

                    // throw new ArgumentException("Like failed with the string " + s);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine(string.Format("{0} did macht inside {1}", s, b));
                }
            };

            check("a%", "abc".IsLike("a%"));
            check("%c", "abc".IsLike("%c"));
            check("%d%", !"abc".IsLike("%d%"));
            check("%john%", "john".IsLike("%john%"));
            check("%john%", !"johb".IsLike("%john%"));
            check("%joh[nb]", "johb".IsLike("%joh[nb]"));
            check("[^z]ack", "Sack".IsLike("[^z]ack"));
            check("[\\-b^]", "^".IsLike("[\\^-b]"));
            check("[\\^]", !"^".IsLike("[^\\-abc]"));
            check("d_n", "dan".IsLike("d_n"));
        }

        #endregion Methods
    }
}