// <copyright file="NumberFormat.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2023.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    /// <summary>
    /// Defines the <see cref="NumberFormat" />.
    /// </summary>
    public class NumberFormat
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NumberFormat"/> class.
        /// </summary>
        /// <param name="identifier">The identifier<see cref="string"/>.</param>
        /// <param name="result">The result<see cref="string"/>.</param>
        /// <param name="supportedBy">The supportedBy<see cref="string"/>.</param>
        /// <param name="precisionSpecifier">The precisionSpecifier<see cref="string"/>.</param>
        /// <param name="defaultPrecisionSpecifier">The defaultPrecisionSpecifier<see cref="string"/>.</param>
        /// <param name="moreInformationLink">The moreInformationLink<see cref="string"/>.</param>
        /// <param name="sample">The sample<see cref="string"/>.</param>
        /// <param name="description">The description<see cref="string"/>.</param>
        public NumberFormat(string identifier, string result, string supportedBy, string precisionSpecifier, string defaultPrecisionSpecifier, string moreInformationLink, string sample, string description)
        {
            this.Identifier = identifier;
            this.Result = result;
            this.SupportedBy = supportedBy;
            this.PrecisionSpecifier = precisionSpecifier;
            this.DefaultPrecisionSpecifier = defaultPrecisionSpecifier;
            this.MoreInformationLink = moreInformationLink;
            this.Description = description;
            this.Sample = sample;
        }

        /// <summary>
        /// Gets or sets the Identifier.
        /// </summary>
        public string Identifier
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Result.
        /// </summary>
        public string Result
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the SupportedBy.
        /// </summary>
        public string SupportedBy
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the PrecisionSpecifier.
        /// </summary>
        public string PrecisionSpecifier
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the DefaultPrecisionSpecifier.
        /// </summary>
        public string DefaultPrecisionSpecifier
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the MoreInformationLink.
        /// </summary>
        public string MoreInformationLink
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