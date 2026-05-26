// <copyright file="DateTimeFormat.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2023.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    /// <summary>
    /// Defines the <see cref="DateTimeFormat" />.
    /// </summary>
    public class DateTimeFormat
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DateTimeFormat"/> class.
        /// </summary>
        /// <param name="identifier">The identifier<see cref="string"/>.</param>
        /// <param name="moreInfo">The moreInformationLink<see cref="string"/>.</param>
        /// <param name="sample">The sample<see cref="string"/>.</param>
        /// <param name="description">The description<see cref="string"/>.</param>
        public DateTimeFormat(string identifier, string description, string moreInfo, string sample)
        {
            this.Identifier = identifier;
            this.Description = description;
            this.MoreInfo = moreInfo;
            this.Sample = sample;
        }

        /// <summary>
        /// Gets or sets the Identifier.
        /// </summary>
        public string Identifier
        {
            get; set;
        }

        ///// <summary>
        ///// Gets or sets the Result.
        ///// </summary>
        // public string Result
        // {
        //    get; set;
        // }

        ///// <summary>
        ///// Gets or sets the SupportedBy.
        ///// </summary>
        // public string SupportedBy
        // {
        //    get; set;
        // }

        ///// <summary>
        ///// Gets or sets the PrecisionSpecifier.
        ///// </summary>
        // public string PrecisionSpecifier
        // {
        //    get; set;
        // }

        ///// <summary>
        ///// Gets or sets the DefaultPrecisionSpecifier.
        ///// </summary>
        // public string DefaultPrecisionSpecifier
        // {
        //    get; set;
        // }

        /// <summary>
        /// Gets or sets the MoreInfo.
        /// </summary>
        public string MoreInfo
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Sample.
        /// </summary>
        public string Sample
        {
            get; set;
        }
    }
}