// <copyright file="MaskWordFilter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#pragma warning disable SA1636 // File header copyright text should match
// <copyright file="MaskWordFilter.cs" >
// Copyright Wang, Edi.
// https://github.com/EdiWang/Edi.WordFilter
// </copyright>
#pragma warning restore SA1636 // File header copyright text should match

namespace LibraryTen.WordFilter
{
    using System.Collections;
    using System.Text;

    /// <summary>
    /// Defines the <see cref="MaskWordFilter" />.
    /// A copy of the original code can be found in
    /// ..\Projects\010 UWP\Edi.WordFilter-master\src\Edi.WordFilter\MaskWordFilter.cs
    /// some samples for german bad words can be found here
    /// https://www.thetraveltart.com/german-swear-words-slang-expletives/.
    /// </summary>
    public class MaskWordFilter : IMaskWordFilter
    {
        #region Fields

        /// <summary>
        /// Defines the filterWords.
        /// </summary>
        private readonly Hashtable filterWords = new Hashtable();

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MaskWordFilter"/> class.
        /// </summary>
        /// <param name="wordSource">The wordSource<see cref="IWordSource"/>.</param>
        /// <param name="replaceWith">The replacewith<see cref="char"/>.</param>
        public MaskWordFilter(IWordSource wordSource, char replaceWith = '*')
        {
            string[]? bannedWords = wordSource.GetWordsArray();
            if (bannedWords != null)
            {
                this.ReplaceWith = replaceWith;
                foreach (var s in bannedWords)
                {
                    this.AddWordToHashtable(s);
                }
            }
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Gets the ReplaceWith.
        /// </summary>
        private char ReplaceWith
        {
            get;
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// The ContainsAnyWord.
        /// </summary>
        /// <param name="content">The content<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public bool ContainsAnyWord(string content)
        {
            lock (this.filterWords)
            {
                var filterChar = true;

                for (var i = 0; i < content.Length; i++)
                {
                    var c = content[i];
                    switch (c)
                    {
                        case '<':
                            filterChar = false;
                            break;

                        case '>':
                            filterChar = true;
                            break;

                        default:
                            if (filterChar)
                            {
                                var fi = this.Match(content, i, out var temp);
                                if (fi != -1)
                                {
                                    return true;
                                }
                            }

                            break;
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// The FilterContent.
        /// </summary>
        /// <param name="content">The content<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public string FilterContent(string content)
        {
            lock (this.filterWords)
            {
                var result = new StringBuilder();
                var filterChar = true;

                for (var i = 0; i < content.Length; i++)
                {
                    var c = content[i];
                    switch (c)
                    {
                        case '<':
                            filterChar = false;
                            break;

                        case '>':
                            filterChar = true;
                            break;

                        default:
                            if (filterChar)
                            {
                                var fi = this.Match(content, i, out var temp);
                                if (fi != -1)
                                {
                                    i = fi;
                                    result.Append(temp);
                                    continue;
                                }
                            }

                            break;
                    }

                    result.Append(c);
                }

                return result.ToString();
            }
        }

        /// <summary>
        /// The AddWordToHashtable.
        /// </summary>
        /// <param name="word">The word<see cref="string"/>.</param>
        private void AddWordToHashtable(string word)
        {
            if (!string.IsNullOrWhiteSpace(word) && !word.Contains("#"))
            {
                var h = this.filterWords;

                foreach (var c in word.ToUpper())
                {
                    if (h != null && !h.ContainsKey(c))
                    {
                        h[c] = new Hashtable();
                    }

                    if (h != null)
                    {
                        var next = h[c] as Hashtable;
                        if (next == null)
                        {
                            return;
                        }
                        h = next;
                    }
                    else
                    {
                        return;
                    }
                }

                if (h != null)
                {
                    h[0] = new Hashtable();
                }
            }
        }

        /// <summary>
        /// The Match.
        /// </summary>
        /// <param name="content">The content<see cref="string"/>.</param>
        /// <param name="index">The index<see cref="int"/>.</param>
        /// <param name="alt">The alt<see cref="StringBuilder"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        private int Match(string content, int index, out StringBuilder alt)
        {
            content = content.ToUpper();
            alt = new StringBuilder();
            bool filterChar = true;

            Hashtable h = this.filterWords;
            int i = index;
            for (; i < content.Length; i++)
            {
                var c = content[i];
                switch (c)
                {
                    case '<':
                        filterChar = false;
                        break;

                    case '>':
                    // If this case is commented, words like s*checkBox will be replaced to
                    // case '*':
                    case '，':
                    case ',':
                        filterChar = true;
                        break;

                    case ' ':
                        break;

                    default:
                        if (filterChar)
                        {
                            if (h != null && h.ContainsKey(c))
                            {
                                var next = h[c] as Hashtable;
                                if (next == null)
                                {
                                    if (h == null || !h.ContainsKey(0))
                                    {
                                        return -1;
                                    }
                                }
                                else
                                {
                                    h = next;
                                    c = this.ReplaceWith;
                                }
                            }
                            else
                            {
                                if (h == null || !h.ContainsKey(0))
                                {
                                    return -1;
                                }
                            }
                        }

                        break;
                }

                alt.Append(c);

                if (h != null && h.ContainsKey(0))
                {
                    return i;
                }
            }

            return h != null && h.ContainsKey(0) ? i : -1;
        }

        #endregion Methods
    }
}