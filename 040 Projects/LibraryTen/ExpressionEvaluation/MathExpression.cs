// <copyright file="MathExpression.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#nullable enable

namespace LibraryTen.ExpressionEvaluator
{
    using System.Globalization;
    using System.Text.RegularExpressions;
    using LibraryTen.Extensions;

    /// <summary>
    /// The math expression.
    /// </summary>
    public partial class MathExpression
    {
        #region Constants

        /// <summary>
        /// number style..
        /// </summary>
        private const NumberStyles NumberStyle = NumberStyles.Float | NumberStyles.AllowThousands;

        #endregion

        #region Fields

        /// <summary>
        /// Defines the FormatProvider.
        /// </summary>
        private static readonly IFormatProvider FormatProvider = new CultureInfo("en-US");

        /// <summary>
        /// Defines the arguments.
        /// </summary>
        private readonly IReadOnlyList<decimal> arguments;

        /// <summary>
        /// Defines the operators.
        /// </summary>
        private readonly IReadOnlyList<MathOperator> operators;

        #endregion

        #region Constructors

        /// <summary>
        /// Maths the expression regex pattern.
        /// Behr, Michael: Added the √ to the GeneratedRegex
        /// </summary>
        /// <returns>A Regex.</returns>
        // [GeneratedRegex(@"(?<!\d)\-?(?:\d+\.\d+|\d+)|\+|\-|\/|\*|\(|\)|\^|\%|\,|\w+")]
        [GeneratedRegex(@"(?<!\d)\-?(?:\d+\.\d+|\d+)|\+|\-|\/|\÷|\*|x|\(|\)|\√|\^|\%|\,|\w+")]
        //[GeneratedRegex(@"(?<!\d)\-?(?:\d+\.\d+|\d+)|\+|\-|\/|\÷|\*|\×|\(|\)|\√|\^|\%|\,pow|\w+")]
        private static partial Regex MathExpressionRegexPattern();
        // 
        /// <summary>
        /// Initializes a new instance of the <see cref="MathExpression"/> class.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <param name="arguments">The arguments.</param>
        public MathExpression(string expression, IEnumerable<decimal>? arguments = null)
        {
            ArgumentNullException.ThrowIfNullOrEmpty(expression, "Expression can't be null or EmptyList.");

            this.Expression = expression.ToLower();
            this.arguments = arguments?.ToList() ?? new List<decimal>();

            var operators = new List<MathOperator>
            {
                new ("+", 2, OperatorPrecedence.Low, x => x[0] + x[1]),
                new ("-", 2, OperatorPrecedence.Low, x => x[0] - x[1]),
                new ("*", 2, OperatorPrecedence.Medium, x => x[0] * x[1]),
                new ("x", 2, OperatorPrecedence.Medium, x => x[0] * x[1]),
                new ("/", 2, OperatorPrecedence.Medium, x => x[0] / x[1]),
                // If any of these "strange" charactes is used, it must be added to the RegexString
                new ("÷", 2, OperatorPrecedence.Medium, x => x[0] / x[1]),
                new ("%", 2, OperatorPrecedence.Medium, x => x[0] % x[1]),

                new ("pi", 0, OperatorPrecedence.Constant, _ => Math.PI.ConvertTo<decimal>()),
                new ("e", 0, OperatorPrecedence.Constant, _ => Math.E.ConvertTo<decimal>()),

                new ("abs",     1, OperatorPrecedence.Medium, x => Math.Abs(x[0])),
                new ("acos",    1, OperatorPrecedence.Medium, x => Math.Acos(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("acosh",   1, OperatorPrecedence.Medium, x => Math.Acosh(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("asin",    1, OperatorPrecedence.Medium, x => Math.Asin(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("asinh",   1, OperatorPrecedence.Medium, x => Math.Asinh(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("atan",    1, OperatorPrecedence.Medium, x => Math.Atan(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("atanh",   1, OperatorPrecedence.Medium, x => Math.Atanh(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("atan2",   2, OperatorPrecedence.Medium, x => Math.Atan2(x[0].ConvertTo<double>(), x[1].ConvertTo<double>()).ConvertTo<decimal>()),
                // Notation: The cube root is typically represented by the radical symbol \(\sqrt[3]{x}\).
                new ("cbrt",    1, OperatorPrecedence.Medium, x => Math.Cbrt(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("ceiling", 1, OperatorPrecedence.Medium, x => Math.Ceiling(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("cos",     1, OperatorPrecedence.Medium, x => Math.Cos(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("cosh",    1, OperatorPrecedence.Medium, x => Math.Cosh(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("exp",     1, OperatorPrecedence.Medium, x => Math.Exp(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("floor",   1, OperatorPrecedence.Medium, x => Math.Floor(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                // new ("FusedMultiplyAdd", 3, OperatorPrecedence.Medium, x => Math.FusedMultiplyAdd(x[0].ConvertTo<double>(), x[1].ConvertTo<double>(), x[2].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("log",     1, OperatorPrecedence.Medium, x => Math.Log(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("log2",    1, OperatorPrecedence.Medium, x => Math.Log2(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("log10",   1, OperatorPrecedence.Medium, x => Math.Log10(x[0].ConvertTo<double>()).ConvertTo<decimal>()),

                new ("pow",     2, OperatorPrecedence.High, x => Math.Pow(x[0].ConvertTo<double>(), x[1].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("sqr",     1, OperatorPrecedence.High, x => Math.Pow(x[0].ConvertTo<double>(), 2).ConvertTo<decimal>()),
                new ("^",       2, OperatorPrecedence.High, x => Math.Pow(x[0].ConvertTo<double>(), x[1].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("round", 2, OperatorPrecedence.Medium, x => Math.Round(x[0], x[1].ConvertTo<int>())),
                // new ("x",     2, OperatorPrecedence.High, x => Math.Pow(x[0].ConvertTo<double>(), x[1].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("sin",     1, OperatorPrecedence.High, x => Math.Sin(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                // new ("sincos",     2, OperatorPrecedence.High, x => Math.SinCos(x[0].ConvertTo<double>(), x[1].ConvertTo<double>()).ConvertTo<decimal>()),

                // new ("sincos",     1, OperatorPrecedence.High, x => Math.SinCos(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("sinh",     1, OperatorPrecedence.High, x => Math.Sinh(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                // Das hier nochmal genau anschauen, insbsondere wie man das Wurzel Symbol zu der Expression hinzufügen kann
                // The square root (√) of the given Number, of in German (2te Wurzel)
                new ("sqrt",    1, OperatorPrecedence.High, x => (decimal)Math.Sqrt((double)x[0])),
                new ("√", 1, OperatorPrecedence.High, x => (decimal)Math.Sqrt((double)x[0])),
                // new ("sqr",    1, OperatorPrecedence.High, x => (decimal)Math.Sqrt((double)x[0])),
                new ("tan",     1, OperatorPrecedence.High, x => Math.Tan(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("tanh",     1, OperatorPrecedence.High, x => Math.Tanh(x[0].ConvertTo<double>()).ConvertTo<decimal>()),
                new ("truncate", 1, OperatorPrecedence.Medium, x => Math.Truncate(x[0])),
                new ("min",     2, OperatorPrecedence.Medium, x => Math.Min(x[0], x[1])),
                new ("max",     2, OperatorPrecedence.Medium, x => Math.Max(x[0], x[1])),

            };

            var x = Math.ScaleB(5, 2);
            var argumentsCount = this.arguments.Count;

            if (argumentsCount > 0)
            {
                // Looks like this is here to add a variable for x
                // but we do not need that here and will not use it
                // operators.Add(new MathOperator("x", 0, OperatorPrecedence.Constant, _ => this.arguments[0]));
            }

            for (var i = 0; i < argumentsCount; i++)
            {
                var index = i;
                operators.Add(new MathOperator($"x{i}", 0, OperatorPrecedence.Constant, _ => this.arguments[index]));
            }

            this.operators = operators;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Expression
        /// </summary>
        internal string Expression
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Calculates the given Expression.
        /// </summary>
        /// <returns>a decimal.</returns>
        public decimal Calculate()
        {
            // this.Expression = this.ReplaceWhitespace(this.Expression, string.Empty);
            this.Expression = this.Expression.RemoveWhitespace();
            var rpn = this.GetReversePolishNotation(this.Expression);

            var stack = new Stack<decimal>();

            try
            {
                foreach (var value in rpn)
                {
                    if (decimal.TryParse(value, NumberStyle, FormatProvider, out var numeric))
                    {
                        Debug.WriteLine($"After parsing: {numeric.GetType()}");
                        stack.Push(numeric);
                        continue;
                    }

                    MathOperator mathOperator = this.operators.FirstOrDefault(x => x.Name == value) ??
                        throw new ArgumentException($"Invalid math expression. Can't find operator or value with name \"{value}\".");

                    if (mathOperator.Precedence is OperatorPrecedence.Constant)
                    {
                        stack.Push(mathOperator.CalculateFunc(Array.Empty<decimal>()));
                        continue;
                    }

                    var operatorNumericCount = mathOperator.NumericCount;

                    if (stack.Count < operatorNumericCount)
                    {
                        throw new ArgumentException($"Invalid math expression, missing value: {this.Expression}.");
                    }

                    var args = new List<decimal>();
                    for (var j = 0; j < operatorNumericCount; j++)
                    {
                        args.Add(stack.Pop());
                    }

                    args.Reverse();

                    // Behr:
                    var result = mathOperator.CalculateFunc(args.ToArray());
                    stack.Push(result);
                }

                if (stack.Count != 1)
                {
                    throw new ArgumentException($"Invalid math expression: {string.Join(string.Empty, rpn.Select(i => i))}.");
                }

                decimal returnValue = stack.Pop();
                return returnValue;
            }
            catch (ArgumentException)
            {
                Debug.WriteLine($"Invalid math expression: {this.Expression}.");
                throw;
            }
            catch (Exception)
            {
                Debug.WriteLine($"Invalid math expression: {this.Expression}.");
                throw;
            }
        }

        public bool TryCalculate(out decimal result)
        {
            result = 0.0m;
            this.Expression = this.Expression.RemoveWhitespace();
            this.Expression = this.Expression.NormalizeBrackets();

            var rpn = this.GetReversePolishNotation(this.Expression);

            var stack = new Stack<decimal>();

            try
            {
                foreach (var value in rpn)
                {
                    if (decimal.TryParse(value, NumberStyle, FormatProvider, out var numeric))
                    {
                        stack.Push(numeric);
                        // Behr, Michael, 2025.12.02:
                        // Extensively test this line of code and re-test all calcualtions
                        result = numeric;
                        continue;
                    }

                    MathOperator? mathOperator = this.operators.FirstOrDefault(x => x.Name == value);

                    Debug.WriteLine($"MathOperator Function: {mathOperator?.CalculateFunc?.ToString()}, Name: {mathOperator?.Name}, Numeric count: {mathOperator?.NumericCount}, Precendence: {mathOperator?.Precedence}");
                    if (mathOperator == null)
                    {
                        return false;
                    }

                    if (mathOperator.Precedence is OperatorPrecedence.Constant)
                    {
                        stack.Push(mathOperator.CalculateFunc(Array.Empty<decimal>()));
                        // Behr, Michael, 2025.12.02:
                        // Extensively test this line of code and re-test all calcualtions
                        result = mathOperator.CalculateFunc(Array.Empty<decimal>());
                        continue;
                    }

                    var operatorNumericCount = mathOperator.NumericCount;

                    if (stack.Count < operatorNumericCount)
                    {
                        return false;
                    }

                    var args = new List<decimal>();
                    for (var j = 0; j < operatorNumericCount; j++)
                    {
                        args.Add(stack.Pop());
                    }

                    args.Reverse();
                    result = mathOperator.CalculateFunc(args.ToArray());
                    stack.Push(result);
                }

                if (stack.Count != 1)
                {
                    return false;
                }
                return true;
            }
            catch (ArgumentException)
            {
                Debug.WriteLine($"Invalid math expression: {this.Expression}.");
                throw;
            }
            catch (Exception)
            {
                Debug.WriteLine($"Invalid math expression: {this.Expression}.");
                throw;
            }
        }

        //[Obsolete("Use StringExtensions.RemoveWhitespace(string s) instead.")]
        //public string NormalizeBrackets(string? value)
        //{
        //    int openingBrackets = value?.ToCharArray().Where(lod => lod == '(').Count() ?? 0;
        //    int closingBrackets = value?.ToCharArray().Where(lod => lod == ')').Count() ?? 0;
        //    if (openingBrackets > closingBrackets)
        //    {
        //        var x = openingBrackets - closingBrackets;
        //        for (int i = 0; i < openingBrackets - closingBrackets; i++)
        //        {
        //            // this.InsertExpression(ExpressionPartType.ClosingBracket, ")");
        //            value += ")";
        //            return value ?? string.Empty;
        //        }
        //    }

        //    return value ?? string.Empty;
        //}

        /// <summary>
        /// Replace whitespace.
        /// </summary>
        /// <param name="input">The input.</param>
        /// <param name="replacement">The replacement.</param>
        /// <returns>A string.</returns>
        [Obsolete("Use StringExtensions.ReplaceWhitespace(string s) instead.")]
        public string ReplaceWhitespace(string input, string replacement)
        {
            string s = new string(input.Where(c => !char.IsWhiteSpace(c)).ToArray());
            return s;
        }



        /// <summary>
        /// Gets the reverse polish notation.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns><![CDATA[IEnumerable<string>]]>.</returns>
        private IEnumerable<string> GetReversePolishNotation(string expression)
        {
            var matches = MathExpressionRegexPattern().Matches(expression) ?? throw new ArgumentException("Invalid math expression.");

            var output = new List<string>();
            var stack = new Stack<(string Name, OperatorPrecedence Precedence)>();

            foreach (var match in matches.Cast<Match>())
            {
                if (match == null || string.IsNullOrEmpty(match.Value))
                {
                    continue;
                }

                var value = match.Value;

                if (double.TryParse(value, NumberStyle, FormatProvider, out var numeric))
                {
                    if (numeric < 0)
                    {
                        var isNegative = output.Count == 0 || stack.Count != 0;

                        if (!isNegative)
                        {
                            stack.Push(("-", OperatorPrecedence.Low));
                            output.Add(Math.Abs(numeric).ToString());
                            continue;
                        }
                    }

                    output.Add(value);
                    continue;
                }

                var @operator = this.operators.FirstOrDefault(x => x.Name == value);
                if (@operator != null)
                {
                    if (@operator.Precedence is OperatorPrecedence.Constant)
                    {
                        output.Add(value);
                        continue;
                    }

                    while (stack.Count > 0)
                    {
                        var (name, precedence) = stack.Peek();
                        if (precedence >= @operator.Precedence)
                        {
                            output.Add(stack.Pop().Name);
                        }
                        else
                        {
                            break;
                        }
                    }

                    stack.Push((value, @operator.Precedence));
                }
                else if (value is "(")
                {
                    stack.Push((value, OperatorPrecedence.Lowest));
                }
                else if (value is ")")
                {
                    var isFound = false;
                    for (var i = stack.Count - 1; i >= 0; i--)
                    {
                        if (stack.Count == 0)
                        {
                            throw new ArgumentException($"Invalid math expression: {expression}.");
                        }

                        var stackValue = stack.Pop().Name;
                        if (stackValue is "(")
                        {
                            isFound = true;
                            break;
                        }

                        output.Add(stackValue);
                    }

                    if (!isFound)
                    {
                        throw new ArgumentException($"Invalid math expression: {expression}.");
                    }
                }
                else if (value is ",")
                {
                    while (stack.Count > 0)
                    {
                        var (name, precedence) = stack.Peek();
                        if (precedence >= OperatorPrecedence.Low)
                        {
                            output.Add(stack.Pop().Name);
                        }
                        else
                        {
                            break;
                        }
                    }
                }
            }

            for (var i = stack.Count - 1; i >= 0; i--)
            {
                var (name, precedence) = stack.Pop();
                if (name is "(")
                {
                    throw new ArgumentException($"Invalid math expression: {expression}.");
                }

                output.Add(name);
            }

            return output;
        }

        #endregion
    }
}