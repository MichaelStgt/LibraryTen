// <copyright file="CurrencyModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.Model
{
    using System.ComponentModel.DataAnnotations;
    using MVVMBase.Abstractions;
    using MVVMBase.Attributes;
    using MVVMBase.Model;
    using SQLite;

    /// <summary>
    /// Defines the <see cref="CurrencyModel" />.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1036:Override methods on comparable types", Justification = "<Pending>")]
    public class CurrencyModel : TableData, IModel
    {
        private int itemOrder = 0;

        public int ItemOrder
        {
            get
            {
                return this.itemOrder;
            }
            set
            {
                this.SetProperty(ref this.itemOrder, value);
            }
        }

        #region Fields

        /// <summary>
        /// Defines the alphabeticCode.
        /// </summary>
        private string? alphabeticCode;

        /// <summary>
        /// Defines the description.
        /// </summary>
        private string? description = string.Empty;

        /// <summary>
        /// The entity.
        /// </summary>
        private string entity = string.Empty;

        /// <summary>
        /// Defines the fractionalUnit.
        /// </summary>
        private string fractionalUnit = string.Empty;

        private int numberToBasic;
        public int NumberToBasic
        {
            get
            {
                return this.numberToBasic;
            }
            set
            {
                this.SetProperty(ref this.numberToBasic, value);
            }
        }

        private string minorUnit = string.Empty;
        public string MinorUnit
        {
            get
            {
                return this.minorUnit;
            }
            set
            {
                this.SetProperty(ref this.minorUnit, value);
            }
        }

        /// <summary>
        /// Defines the name.
        /// </summary>
        private string name = string.Empty;

        /// <summary>
        /// Defines the numericCode.
        /// </summary>
        private string numericCode = string.Empty;

        /// <summary>
        /// Defines the priority.
        /// </summary>
        private int priority = 0;

        /// <summary>
        /// Defines the symbol.
        /// </summary>
        private string? symbol;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyModel"/> class.
        /// </summary>
        public CurrencyModel()
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the AlphabeticCode.
        /// </summary>
        public string? AlphabeticCode
        {
            get
            {
                return this.alphabeticCode;
            }

            set
            {
                this.SetProperty(ref this.alphabeticCode, value);
            }
        }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string? Description
        {
            get
            {
                return this.description;
            }

            set
            {
                this.SetProperty(ref this.description, value);
            }
        }

        /// <summary>
        /// Gets or sets the Entity.
        /// </summary>
        public string Entity
        {
            get
            {
                return this.entity;
            }
            set
            {
                this.SetProperty(ref this.entity, value);
            }
        }

        /// <summary>
        /// Gets or sets the FractionalUnit.
        /// </summary>
        public string FractionalUnit
        {
            get
            {
                return this.fractionalUnit;
            }
            set
            {
                this.SetProperty(ref this.fractionalUnit, value);
            }
        }

        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MVVMBaseTen.Resources.StringResources))]
        [UndoRedo]
        public string Name
        {
            get
            {
                return this.name;
            }

            set
            {
                this.SetProperty(ref this.name, value.Trim());
            }
        }

        /// <summary>
        /// Gets or sets the NumericCode.
        /// </summary>
        public string NumericCode
        {
            get
            {
                return this.numericCode;
            }
            set
            {
                this.SetProperty(ref this.numericCode, value);
            }
        }

        /// <summary>
        /// Gets or sets the Priority.
        /// </summary>
        [Indexed] // Indexing improves sorting performance
        public int Priority
        {
            get
            {
                return this.priority;
            }
            set
            {
                this.SetProperty(ref this.priority, value);
            }
        }

        /// <summary>
        /// Gets or sets the Symbol.
        /// </summary>
        public string? Symbol
        {
            get
            {
                return this.symbol;
            }

            set
            {
                this.SetProperty(ref this.symbol, value);
            }
        }

        #endregion
    }
}
