// <copyright file="CodeComments.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen
{
    /// <summary>
    /// Defines the <see cref="CodeComments" />.
    /// </summary>
    internal class CodeComments
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CodeComments"/> class.
        /// </summary>
        [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.17763")]
        [System.Runtime.Versioning.SupportedOSPlatform("android21.0")]
        [System.Runtime.Versioning.SupportedOSPlatform("ios13.0")]
        [System.Runtime.Versioning.SupportedOSPlatform("maccatalyst15.0")]
        public CodeComments()
        {
        }

        #endregion

        #region Methods

        /// <summary>
        /// The ReturnSomeType.
        /// </summary>
        /// <returns>The <see cref="Task{TResult}"/> of <see cref="bool"/>.</returns>
        public static async Task<bool?> ReturnSomeType()
        {
            await Task.Delay(1);
            return true;
        }

        #endregion
    }
}
