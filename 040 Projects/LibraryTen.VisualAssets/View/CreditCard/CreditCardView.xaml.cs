// <copyright file="CreditCardView.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    using LibraryTen.VisualAssets.Helpers;
    // using LibraryTen.VisualAssets.Helpers.ExtensionMethods;
    using LibraryTen.VisualAssets.Resources;
    using LibraryTen.VisualAssets.Resources.Generated;
    using System.Globalization;
    using LibraryTen.Extensions;

    /// <summary>
    /// Defines the <see cref="CreditCardView" />.
    /// </summary>
    public partial class CreditCardView : Border
    {
        #region Fields

        /// <summary>
        /// Defines the CardNumberProperty.
        /// </summary>
        public static readonly BindableProperty CardNumberProperty =
            BindableProperty.Create(
            nameof(CardNumber),
            typeof(string),
            typeof(CreditCardView),
            defaultValue: default,
            propertyChanged: OnCardNumberPropertyChanged);

        /// <summary>
        /// Defines the CardValidationCodeProperty.
        /// </summary>
        public static readonly BindableProperty CardValidationCodeProperty =
            BindableProperty.Create(
            nameof(CardValidationCode),
            typeof(string),
            typeof(CreditCardView),
            defaultValue: "-",
            propertyChanged: OnCardValidationCodePropertyChanged);

        /// <summary>
        /// Defines the ExpirationDateProperty.
        /// </summary>
        public static readonly BindableProperty ExpirationDateProperty =
            BindableProperty.Create(
            nameof(ExpirationDate),
            typeof(DateTime),
            typeof(CreditCardView),
            defaultValue: DateTime.Now,
            propertyChanged: OnExpirationDatePropertyChanged);

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CreditCardView"/> class.
        /// </summary>
        public CreditCardView()
        {
            this.InitializeComponent();
            // BackgroundColor = "Default".ToColorFromResource();

            // BackgroundColor = this.Resources.ToColorFromResource("Default");
            BackgroundColor = this.Resources.FindResource<Color>("Default");

            //CreditCardImageLabel.Text = "\uf09d";
            //CreditCardImageLabel.FontFamily = "FA6Regular";
            CreditCardImageLabel.Text = "\uf09d";
            CreditCardImageLabel.Text = MaterialSymbols.Credit_card;
            CreditCardImageLabel.FontFamily = FontDefinitions.MaterialSymbolsOutlinedThinFontFamily;
            ExpirationDateLabel.Text = "-";
            CardValidationCodeLabel.Text = "-";
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the CardNumber.
        /// </summary>
        public string CardNumber
        {
            get
            {
                return (string)this.GetValue(CardNumberProperty);
            }

            set
            {
                this.SetValue(CardNumberProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the CardValidationCode.
        /// </summary>
        public string CardValidationCode
        {
            get
            {
                return (string)this.GetValue(CardValidationCodeProperty);
            }

            set
            {
                this.SetValue(CardValidationCodeProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the ExpirationDate.
        /// </summary>
        public DateTime ExpirationDate
        {
            get
            {
                return (DateTime)this.GetValue(ExpirationDateProperty);
            }

            set
            {
                this.SetValue(ExpirationDateProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnCardNumberPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnCardNumberPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            CreditCardView declaringType = (CreditCardView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCardNumberPropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCardValidationCodePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnCardValidationCodePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            CreditCardView declaringType = (CreditCardView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCardValidationCodePropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The OnExpirationDatePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnExpirationDatePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            CreditCardView declaringType = (CreditCardView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnExpirationDatePropertyChanged((DateTime)oldValue, (DateTime)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCardNumberPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string"/>.</param>
        /// <param name="newValue">The newValue<see cref="string"/>.</param>
        private void OnCardNumberPropertyChanged(string oldValue, string newValue)
        {
            //if (bindable is not CreditCardView creditCardView)
            //    return;

            this.SetCreditCardNumber();
        }

        /// <summary>
        /// The OnCardValidationCodePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string"/>.</param>
        /// <param name="newValue">The newValue<see cref="string"/>.</param>
        private void OnCardValidationCodePropertyChanged(string oldValue, string newValue)
        {
            this.SetCardValidationCode();
        }

        /// <summary>
        /// The OnExpirationDatePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="DateTime"/>.</param>
        /// <param name="newValue">The newValue<see cref="DateTime"/>.</param>
        private void OnExpirationDatePropertyChanged(DateTime oldValue, DateTime newValue)
        {
            this.SetExpirationDate();
        }

        /// <summary>
        /// The SetCardValidationCode.
        /// </summary>
        private void SetCardValidationCode()
        {
            CardValidationCodeLabel.Text = CardValidationCode;
        }

        /// <summary>
        /// The SetCreditCardNumber.
        /// </summary>
        private void SetCreditCardNumber()
        {
            if (string.IsNullOrEmpty(CardNumber))
            {
                // BackgroundColor = Application.Current?.Resources["Default"] as Color;
                // BackgroundColor = this.Resources.ToColorFromResource("Default");
                BackgroundColor = this.Resources.FindResource<Color>("Default");
                // CreditCardImageLabel.Text = "\uf09d";
                CreditCardProviderLabel.Text = "Default";
                CreditCardImageLabel.Text = MaterialSymbols.Credit_card;
                CreditCardImageLabel.FontFamily = FontDefinitions.MaterialSymbolsOutlinedThinFontFamily;
            }

            if (long.TryParse(CardNumber, out long cardNumberAsLong))
            {
                CreditCardNumber.Text =
                    string.Format("{0:0000  0000  0000  0000}", cardNumberAsLong);
            }
            else
            {
                CreditCardNumber.Text = "-";
            }

            var normalizedCardNumber = CardNumber.Replace("-", string.Empty);

            if (CreditCardTypeRegexHelper.AmericanExpress.IsMatch(normalizedCardNumber))
            {
                // BackgroundColor = "AmericanExpress".ToColorFromResource();
                // BackgroundColor = this.Resources.ToColorFromResource("AmericanExpress");
                BackgroundColor = this.Resources.FindResource<Color>("AmericanExpress");
                CreditCardProviderLabel.Text = "American Express";
                CreditCardImageLabel.Text = "\uf1f3";
                CreditCardImageLabel.FontFamily = FontDefinitions.FontAwesome7BrandsFontFamily;
            }
            else if (CreditCardTypeRegexHelper.DinersClub.IsMatch(normalizedCardNumber))
            {
                // BackgroundColor = "DinersClub".ToColorFromResource();
                // BackgroundColor = this.Resources.ToColorFromResource("DinersClub");
                BackgroundColor = this.Resources.FindResource<Color>("DinersClub");
                CreditCardProviderLabel.Text = "Diners Club";
                CreditCardImageLabel.Text = "\uf24c";
                CreditCardImageLabel.FontFamily = FontDefinitions.FontAwesome7BrandsFontFamily;
            }
            else if (CreditCardTypeRegexHelper.Discover.IsMatch(normalizedCardNumber))
            {
                // BackgroundColor = "Discover".ToColorFromResource();
                // BackgroundColor = this.Resources.ToColorFromResource("Discover");
                BackgroundColor = this.Resources.FindResource<Color>("Discover");

                CreditCardProviderLabel.Text = "Discover";
                CreditCardImageLabel.Text = "\uf1f2";
                CreditCardImageLabel.FontFamily = FontDefinitions.FontAwesome7BrandsFontFamily;
            }
            else if (CreditCardTypeRegexHelper.JCB.IsMatch(normalizedCardNumber))
            {
                // BackgroundColor = "JCB".ToColorFromResource();
                // BackgroundColor = this.Resources.ToColorFromResource("JCB");
                BackgroundColor = this.Resources.FindResource<Color>("JCB");
                CreditCardProviderLabel.Text = "JCB";
                CreditCardImageLabel.Text = "\uf24b";
                CreditCardImageLabel.FontFamily = FontDefinitions.FontAwesome7BrandsFontFamily;
            }
            else if (CreditCardTypeRegexHelper.MasterCard.IsMatch(normalizedCardNumber))
            {
                // BackgroundColor = "MasterCard".ToColorFromResource();
                // BackgroundColor = this.Resources.ToColorFromResource("MasterCard");
                BackgroundColor = this.Resources.FindResource<Color>("MasterCard");
                CreditCardProviderLabel.Text = "MasterCard";
                CreditCardImageLabel.Text = "\uf1f1";
                CreditCardImageLabel.FontFamily = FontDefinitions.FontAwesome7BrandsFontFamily;
            }
            else if (CreditCardTypeRegexHelper.Visa.IsMatch(normalizedCardNumber))
            {
                // BackgroundColor = "Visa".ToColorFromResource();
                // BackgroundColor = this.Resources.ToColorFromResource("Visa");
                BackgroundColor = this.Resources.FindResource<Color>("Visa");
                CreditCardProviderLabel.Text = "Visa";
                CreditCardImageLabel.Text = "\uf1f0";
                CreditCardImageLabel.FontFamily = FontDefinitions.FontAwesome7BrandsFontFamily;
            }
            else
            {
                // BackgroundColor = "Default".ToColorFromResource();
                // BackgroundColor = this.Resources.ToColorFromResource("Default");
                BackgroundColor = this.Resources.FindResource<Color>("Default");
                CreditCardProviderLabel.Text = "Default";
                //CreditCardImageLabel.Text = "\uf09d";
                //CreditCardImageLabel.FontFamily = "FA6Regular";
                //CreditCardImageLabel.Text = MaterialSymbols.Credit_card;
                //CreditCardImageLabel.FontFamily = FontDefinitions.MaterialSymbolsOutlinedThinFontFamily;
            }
        }

        /// <summary>
        /// The SetExpirationDate.
        /// </summary>
        private void SetExpirationDate()
        {
            ExpirationDateLabel.Text = ExpirationDate.ToString("MM/yy",
                CultureInfo.InvariantCulture);
        }

        #endregion
    }
}
