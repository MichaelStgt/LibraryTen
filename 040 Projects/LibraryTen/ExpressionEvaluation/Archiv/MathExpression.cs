// <copyright file="MathExpression.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2023.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.ExpressionEvaluator;

using System.Globalization;
using System.Text.RegularExpressions;

/// <summary>
/// The math expression.
/// </summary>
public partial class MathExpression
{
    #region Fields

    /// <summary>
    /// number style.
    /// </summary>
    private const NumberStyles NumberStyle = NumberStyles.Float | NumberStyles.AllowThousands;

    /// <summary>
    /// Defines the FormatProvider.
    /// </summary>
    private static readonly IFormatProvider FormatProvider = new CultureInfo("en-US");

    /// <summary>
    /// Defines the arguments.
    /// </summary>
    private readonly IReadOnlyList<double> arguments;

    /// <summary>
    /// Defines the operators.
    /// </summary>
    private readonly IReadOnlyList<MathOperator> operators;

    /// <summary>
    /// Defines the sWhitespace.
    /// </summary>
    private readonly Regex sWhitespace = new Regex(@"\s+");

    #endregion

    /// <summary>
    /// Initializes a new instance of the <see cref="MathExpression"/> class.
    /// </summary>
    /// <param name="expression">The expression.</param>
    /// <param name="arguments">The arguments.</param>
    public MathExpression(string expression, IEnumerable<double>? arguments = null)
    {
        ArgumentNullException.ThrowIfNullOrEmpty(expression, "Expression can't be null or empty.");

        this.Expression = expression.ToLower();
        this.arguments = arguments?.ToList() ?? new List<double>();

        var operators = new List<MathOperator>
        {
            new ("+", 2, MathOperatorPrecedence.Low, x => x[0] + x[1]),
            new ("-", 2, MathOperatorPrecedence.Low, x => x[0] - x[1]),
            new ("*", 2, MathOperatorPrecedence.Medium, x => x[0] * x[1]),
            new ("×", 2, MathOperatorPrecedence.Medium, x => x[0] * x[1]),
            new ("/", 2, MathOperatorPrecedence.Medium, x => x[0] / x[1]),
            new ("÷", 2, MathOperatorPrecedence.Medium, x => x[0] / x[1]),
            new ("%", 2, MathOperatorPrecedence.Medium, x => x[0] % x[1]),
            new ("abs", 1, MathOperatorPrecedence.Medium, x => Math.Abs(x[0])),
            new ("acos", 1, MathOperatorPrecedence.Medium, x => Math.Acos(x[0])),
            new ("asin", 1, MathOperatorPrecedence.Medium, x => Math.Asin(x[0])),
            new ("atan", 1, MathOperatorPrecedence.Medium, x => Math.Atan(x[0])),
            new ("atan2", 2, MathOperatorPrecedence.Medium, x => Math.Atan2(x[0], x[1])),
            new ("ceiling", 1, MathOperatorPrecedence.Medium, x => Math.Ceiling(x[0])),
            new ("cos", 1, MathOperatorPrecedence.Medium, x => Math.Cos(x[0])),
            new ("cosh", 1, MathOperatorPrecedence.Medium, x => Math.Cosh(x[0])),
            new ("exp", 1, MathOperatorPrecedence.Medium, x => Math.Exp(x[0])),
            new ("floor", 1, MathOperatorPrecedence.Medium, x => Math.Floor(x[0])),
            new ("ieeeremainder", 2, MathOperatorPrecedence.Medium, x => Math.IEEERemainder(x[0], x[1])),
            new ("log", 2, MathOperatorPrecedence.Medium, x => Math.Log(x[0], x[1])),
            new ("log10", 1, MathOperatorPrecedence.Medium, x => Math.Log10(x[0])),
            new ("max", 2, MathOperatorPrecedence.Medium, x => Math.Max(x[0], x[1])),
            new ("min", 2, MathOperatorPrecedence.Medium, x => Math.Min(x[0], x[1])),
            new ("pow", 2, MathOperatorPrecedence.Medium, x => Math.Pow(x[0], x[1])),
            new ("round", 2, MathOperatorPrecedence.Medium, x => Math.Round(x[0], Convert.ToInt32(x[1]))),
            new ("sign", 1, MathOperatorPrecedence.Medium, x => Math.Sign(x[0])),
            new ("sin", 1, MathOperatorPrecedence.Medium, x => Math.Sin(x[0])),
            new ("sinh", 1, MathOperatorPrecedence.Medium, x => Math.Sinh(x[0])),
            new ("sqrt", 1, MathOperatorPrecedence.Medium, x => Math.Sqrt(x[0])),
            new ("tan", 1, MathOperatorPrecedence.Medium, x => Math.Tan(x[0])),
            new ("tanh", 1, MathOperatorPrecedence.Medium, x => Math.Tanh(x[0])),
            new ("truncate", 1, MathOperatorPrecedence.Medium, x => Math.Truncate(x[0])),
            new ("^", 2, MathOperatorPrecedence.High, x => Math.Pow(x[0], x[1])),
            new ("pi", 0, MathOperatorPrecedence.Constant, _ => Math.PI),
            new ("e", 0, MathOperatorPrecedence.Constant, _ => Math.E),
        };

        var argumentsCount = this.arguments.Count;

        if (argumentsCount > 0)
        {
            operators.Add(new MathOperator("x", 0, MathOperatorPrecedence.Constant, _ => this.arguments[0]));
        }

        for (var i = 0; i < argumentsCount; i++)
        {
            var index = i;
            operators.Add(new MathOperator($"x{i}", 0, MathOperatorPrecedence.Constant, _ => this.arguments[index]));
        }

        this.operators = operators;
    }

    /// <summary>
    /// Gets or Sets the expression.
    /// </summary>
    internal string Expression
    {
        get;

        set;
    }

    /// <summary>
    /// Replace whitespace.
    /// </summary>
    /// <param name="input">The input.</param>
    /// <param name="replacement">The replacement.</param>
    /// <returns>A string.</returns>
    public string ReplaceWhitespace(string input, string replacement)
    {
        string s = new string(input/*.ToCharArray()*/.Where(c => !char.IsWhiteSpace(c)).ToArray());
        return s;
    }

    /// <summary>
    /// Calculates the given Expression.
    /// </summary>
    /// <exception cref="ArgumentException">thrown, if the Expression is invalid or incomplete </exception>
    /// <returns>A double.</returns>
    public double Calculate()
    {
        this.Expression = this.ReplaceWhitespace(this.Expression, string.Empty);
        var rpn = this.GetReversePolishNotation(this.Expression);

        var stack = new Stack<double>();

        foreach (var value in rpn)
        {
            if (double.TryParse(value, NumberStyle, FormatProvider, out var numeric))
            {
                stack.Push(numeric);
                continue;
            }

            var mathOperator = this.operators.FirstOrDefault(x => x.Name == value) ??
                throw new ArgumentException($"Invalid math expression. Can't find operator or value with name \"{value}\".");

            if (mathOperator.Precedence is MathOperatorPrecedence.Constant)
            {
                stack.Push(mathOperator.CalculateFunc(Array.Empty<double>()));
                continue;
            }

            var operatorNumericCount = mathOperator.NumericCount;

            if (stack.Count < operatorNumericCount)
            {
                throw new ArgumentException($"Invalid math expression: {this.Expression}.");
            }

            var args = new List<double>();
            for (var j = 0; j < operatorNumericCount; j++)
            {
                args.Add(stack.Pop());
            }

            args.Reverse();

            stack.Push(mathOperator.CalculateFunc(args.ToArray()));
        }

        if (stack.Count != 1)
        {
            throw new ArgumentException($"Invalid math expression: {this.Expression}.");
        }

        return stack.Pop();
    }

    /// <summary>
    /// Maths the expression regex pattern.
    /// </summary>
    /// <returns>A Regex.</returns>
    // [GeneratedRegex(@"(?<!\d)\-?(?:\d+\.\d+|\d+)|\+|\-|\/|\*|\(|\)|\^|\%|\,|\w+")]
    [GeneratedRegex(@"(?<!\d)\-?(?:\d+\.\d+|\d+)|\+|\-|\/|\÷|\*|\×|\(|\)|\√|\^|\%|\,|\w+")]
    private static partial Regex MathExpressionRegexPattern();

    /// <summary>
    /// Gets the reverse polish notation.
    /// </summary>
    /// <param name="expression">The expression.</param>
    /// <returns><![CDATA[IEnumerable<string>]]></returns>
    private IEnumerable<string> GetReversePolishNotation(string expression)
    {
        var matches = MathExpressionRegexPattern().Matches(expression) ?? throw new ArgumentException($"Invalid math expression: {expression}.");

        var output = new List<string>();
        var stack = new Stack<(string Name, MathOperatorPrecedence Precedence)>();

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
                        stack.Push(("-", MathOperatorPrecedence.Low));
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
                if (@operator.Precedence is MathOperatorPrecedence.Constant)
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
                stack.Push((value, MathOperatorPrecedence.Lowest));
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
                    if (precedence >= MathOperatorPrecedence.Low)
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
}