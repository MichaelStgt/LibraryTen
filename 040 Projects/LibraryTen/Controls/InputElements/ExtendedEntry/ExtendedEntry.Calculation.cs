// <copyright file="ExtendedEntry.Calculation.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Globalization;

    public partial class ExtendedEntry
    {
        private void Calculate()
        {
            try
            {
                string? inputValue = this.Text ?? string.Empty;
                char decimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator.ToCharArray().First();
                char invariantDecimalSeparator = CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator.ToCharArray().First();
                bool isSingleValue = inputValue.ToCharArray().All(x => char.IsDigit(x) || x == decimalSeparator || x == invariantDecimalSeparator);

                if (string.IsNullOrEmpty(inputValue))
                {
                    return;
                }

                // we do not need to calculate a single value (once the user enters only digits, and not an expression)
                if (false && isSingleValue)
                {
                    return;
                }

                var currentFormat = CultureInfo.CurrentCulture.NumberFormat;
                //    var invariantFormat = CultureInfo.InvariantCulture.NumberFormat;

                // var normalized = inputValue; //.NormalizeForInvariant(); // NormalizeForInvariant(inputValue);

                //if (string.IsNullOrEmpty(normalized))
                //{
                //    return;
                //}

                // this.NormalizeBrackets(inputValue);
                // string? inputValue = this.StackedString;
                string? oldValue = inputValue;

                LibraryTen.Converter.MathExpressionConverter mathExpressionConverter = new LibraryTen.Converter.MathExpressionConverter();
                object? result = 0.0;

                var convertResult = ((LibraryTen.Converter.ILibraryValueConverter)mathExpressionConverter).Convert(27.0d, typeof(double), inputValue, CultureInfo.InvariantCulture) ?? throw new NullReferenceException();
                // this.Text += " = " + convertResult.ToString();

                convertResult = ((LibraryTen.Converter.ILibraryValueConverter)mathExpressionConverter).Convert(27, typeof(double), inputValue, CultureInfo.InvariantCulture) ?? throw new NullReferenceException();
                // this.Text += ", " + convertResult?.ToString();
                convertResult = mathExpressionConverter.ConvertFrom(27.0d, inputValue, CultureInfo.InvariantCulture);

                // Todo: Add a Property to allow passing in variables or any other objects needed for calculation
                LibraryTen.Maui.MathExpression exp = new LibraryTen.Maui.MathExpression(inputValue, new List<object?> { /*27*/ });
                bool? b = exp.TryCalculateResult(out object? calculatedValue1);

                if (b == true && calculatedValue1 != null)
                {
                    //if (calculatedValue1 is decimal d)
                    //{
                    //    calculatedValue1 = d.ToString(CultureInfo.InvariantCulture);
                    //}

                    //if (calculatedValue1 is double doub)
                    //{
                    //    calculatedValue1 = doub.ToString(CultureInfo.InvariantCulture);
                    //}

                    this.Text += " == " + calculatedValue1.ToString().NormalizeForInvariant();
                }
                else
                {
                    Debug.WriteLine($"Could not calculate the expression: {inputValue}");
                }
            }
            catch (System.OverflowException oe)
            {
                Debug.WriteLine($"System.ArgumentException: {oe.Message}");
            }
            catch (System.ArgumentException ae)
            {
                Debug.WriteLine($"System.ArgumentException: {ae.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception: {ex.Message}");
            }

        }

        /// <summary>
        /// Event that is fired on text changed if the entry can calculate is completed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void ExtendedEntry_CanCalculatedCompleted(object? sender, EventArgs e)
        {
            this.Calculate();
        }
    }
}
