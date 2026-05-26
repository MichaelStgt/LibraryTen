// <copyright file="MathExpression.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Maui;

using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using LibraryTen.Core;

#region Enums

/// <summary>
/// Defines the MathTokenType.
/// </summary>
enum MathTokenType
{
    /// <summary>
    /// Defines the Value.
    /// </summary>
    Value,

    /// <summary>
    /// Defines the Operator.
    /// </summary>
    Operator,
}

#endregion

/// <summary>
/// Defines the <see cref="MathExpression" />.
/// </summary>
public partial class MathExpression
{
    #region Fields

    /// <summary>
    /// Defines the operators.
    /// </summary>
    readonly IReadOnlyList<MathOperator> operators;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="MathExpression"/> class.
    /// </summary>
    /// <param name="expression">The expression<see cref="string"/>.</param>
    /// <param name="arguments">The arguments<see cref="IReadOnlyList{object}"/>.</param>
    internal MathExpression(in string expression, in IReadOnlyList<object?> arguments)
    {
        ArgumentException.ThrowIfNullOrEmpty(expression, "Expression can't be null or empty.");
        ArgumentNullException.ThrowIfNull(arguments, "Arguments cannot be null.");

        this.Expression = expression.ToLower();

        List<MathOperator> operators =
        [
            new ("+", 2, x => Convert.ToDouble(x[0]) + Convert.ToDouble(x[1])),
            new ("-", 2, x => Convert.ToDouble(x[0]) - Convert.ToDouble(x[1])),
            new ("*", 2, x => Convert.ToDouble(x[0]) * Convert.ToDouble(x[1])),
            new ("/", 2, x => Convert.ToDouble(x[0]) / Convert.ToDouble(x[1])),
            new ("%", 2, x => Convert.ToDouble(x[0]) % Convert.ToDouble(x[1])),

            new ("and", 2, x => ConvertToBoolean(x[0]) ? x[1] : x[0]),
            new ("or", 2, x => ConvertToBoolean(x[0]) ? x[0] : x[1]),

            new ("==", 2, x => object.Equals(x[0], x[1])),
            new ("!=", 2, x => !object.Equals(x[0], x[1])),

            new ("ge", 2, x => Convert.ToDouble(x[0]) >= Convert.ToDouble(x[1])),
            new ("gt", 2, x => Convert.ToDouble(x[0]) > Convert.ToDouble(x[1])),
            new ("le", 2, x => Convert.ToDouble(x[0]) <= Convert.ToDouble(x[1])),
            new ("lt", 2, x => Convert.ToDouble(x[0]) < Convert.ToDouble(x[1])),
            new ("neg", 1, x => -Convert.ToDouble(x[0])),
            new ("not", 1, x => !ConvertToBoolean(x[0])),
            new ("if", 3, x => ConvertToBoolean(x[0]) ? x[1] : x[2]),

            new ("abs", 1, x => Math.Abs(Convert.ToDouble(x[0]))),
            new ("acos", 1, x => Math.Acos(Convert.ToDouble(x[0]))),
            new ("asin", 1, x => Math.Asin(Convert.ToDouble(x[0]))),
            new ("atan", 1, x => Math.Atan(Convert.ToDouble(x[0]))),
            new ("atan2", 2, x => Math.Atan2(Convert.ToDouble(x[0]), Convert.ToDouble(x[1]))),
            new ("ceiling", 1, x => Math.Ceiling(Convert.ToDouble(x[0]))),
            new ("cos", 1, x => Math.Cos(Convert.ToDouble(x[0]))),
            new ("cosh", 1, x => Math.Cosh(Convert.ToDouble(x[0]))),
            new ("exp", 1, x => Math.Exp(Convert.ToDouble(x[0]))),
            new ("floor", 1, x => Math.Floor(Convert.ToDouble(x[0]))),
            new ("ieeeremainder", 2, x => Math.IEEERemainder(Convert.ToDouble(x[0]), Convert.ToDouble(x[1]))),
            new ("log", 2, x => Math.Log(Convert.ToDouble(x[0]), Convert.ToDouble(x[1]))),
            new ("log10", 1, x => Math.Log10(Convert.ToDouble(x[0]))),
            new ("max", 2, x => Math.Max(Convert.ToDouble(x[0]), Convert.ToDouble(x[1]))),
            new ("min", 2, x => Math.Min(Convert.ToDouble(x[0]), Convert.ToDouble(x[1]))),
            new ("pow", 2, x => Math.Pow(Convert.ToDouble(x[0]), Convert.ToDouble(x[1]))),
            new ("round", 2, x => Math.Round(Convert.ToDouble(x[0]), Convert.ToInt32(x[1]))),
            new ("sign", 1, x => Math.Sign(Convert.ToDouble(x[0]))),
            new ("sin", 1, x => Math.Sin(Convert.ToDouble(x[0]))),
            new ("sinh", 1, x => Math.Sinh(Convert.ToDouble(x[0]))),
            new ("sqrt", 1, x => Math.Sqrt(Convert.ToDouble(x[0]))),
            new ("tan", 1, x => Math.Tan(Convert.ToDouble(x[0]))),
            new ("tanh", 1, x => Math.Tanh(Convert.ToDouble(x[0]))),
            new ("truncate", 1, x => Math.Truncate(Convert.ToDouble(x[0]))),
            new ("int", 1, x => Convert.ToInt32(x[0])),
            new ("double", 1, x => Convert.ToDouble(x[0])),
            new ("bool", 1, x => Convert.ToBoolean(x[0])),
            new ("str", 1, x => x[0]?.ToString()),
            new ("len", 1, x => x[0]?.ToString()?.Length),
            new ("^", 2, x => Math.Pow(Convert.ToDouble(x[0]), Convert.ToDouble(x[1]))),
            new ("pi", 0, _ => Math.PI),
            new ("e", 0, _ => Math.E),
            new ("true", 0, _ => true),
            new ("false", 0, _ => false),
            new ("null", 0, _ => null),
        ];

        if (arguments.Count > 0)
        {
            var firstArgument = arguments[0];
            operators.Add(new MathOperator("popOver", 0, _ => firstArgument));
        }

        for (var i = 0; i < arguments.Count; i++)
        {
            var currentArgument = arguments[i];
            operators.Add(new MathOperator($"popOver{i}", 0, _ => currentArgument));
        }

        this.operators = operators;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the BinaryMappingDictionary.
    /// </summary>
    static ReadOnlyDictionary<string, string> BinaryMappingDictionary
    {
        get;
    } = new Dictionary<string, string>
    {
        { "<", "lt" },
        { "<=", "le" },
        { ">", "gt" },
        { ">=", "ge" },
        { "&&", "and" },
        { "||", "or" }
    }.AsReadOnly();

    /// <summary>
    /// Gets the UnaryMappingDictionary.
    /// </summary>
    static ReadOnlyDictionary<string, string> UnaryMappingDictionary
    {
        get;
    } = new Dictionary<string, string>
    {
        { "-", "neg" },
        { "!", "not" }
    }.AsReadOnly();

    /// <summary>
    /// Gets the Expression.
    /// </summary>
    string Expression
    {
        get;
    }

    /// <summary>
    /// Gets or sets the ExpressionIndex.
    /// </summary>
    int ExpressionIndex
    {
        get; set;
    }

    /// <summary>
    /// Gets or sets the PatternMatch.
    /// </summary>
    Match PatternMatch { get; set; } = Match.Empty;

    /// <summary>
    /// Gets the RPN.
    /// </summary>
    List<MathToken> RPN { get; } = [];

    #endregion

    #region Methods

    /// <summary>
    /// The CalculateResult.
    /// </summary>
    /// <returns>The <see cref="object"/>.</returns>
    public object? CalculateResult()
    {
        if (!this.ParseExpression())
        {
            throw new ArgumentException("Math Expression Invalid. Failed to parse math expression.");
        }

        var stack = new Stack<object?>();

        foreach (var token in this.RPN)
        {
            if (token.Type is MathTokenType.Value)
            {
                stack.Push(token.Value);
                continue;
            }

            var mathOperator = this.operators.FirstOrDefault(x => x.Name == token.Text) ?? throw new ArgumentException($"Math Expression Invalid. Can't find operator or value with name \"{token.Text}\".");

            if (mathOperator.NumericCount is 0)
            {
                stack.Push(mathOperator.CalculateFunc([]));
                continue;
            }

            var operatorNumericCount = mathOperator.NumericCount;

            if (stack.Count < operatorNumericCount)
            {
                throw new ArgumentException($"Math Expression Invalid. Insufficient parameters to operator \"{mathOperator.Name}\".");
            }

            bool containsNullArgument = false;
            List<object?> args = [];

            for (var j = 0; j < operatorNumericCount; j++)
            {
                object? val = stack.Pop();
                args.Add(val);
                containsNullArgument = containsNullArgument || val is null;
            }

            args.Reverse();

            containsNullArgument = mathOperator.Name switch
            {
                "if" => args[0] is null,
                "and" or "or" or "==" or "!=" => false,
                _ => containsNullArgument
            };

            stack.Push(!containsNullArgument ? mathOperator.CalculateFunc([.. args]) : null);
        }

        return stack.Count switch
        {
            0 => throw new InvalidOperationException($"Math Expression Invalid. Stack is unexpectedly empty."),
            > 1 => throw new InvalidOperationException($"Math Expression Invalid. Stack unexpectedly contains multiple items ({stack.Count}) items when it should contain only the final result."),
            _ => stack.Pop()
        };
    }

    public bool? TryCalculateResult(out object? result)
    {
        if (!this.ParseExpression())
        {
            throw new ArgumentException("Math Expression Invalid. Failed to parse math expression.");
        }

        var stack = new Stack<object?>();

        foreach (var token in this.RPN)
        {
            if (token.Type is MathTokenType.Value)
            {
                stack.Push(token.Value);
                continue;
            }

            var x = this.operators.FirstOrDefault(x => x.Name == token.Text);
            if (x == null)
            {
                result = null;
                return false;
            }

            var mathOperator = this.operators.FirstOrDefault(x => x.Name == token.Text) ?? throw new ArgumentException($"Math Expression Invalid. Can't find operator or value with name \"{token.Text}\".");

            if (mathOperator.NumericCount is 0)
            {
                stack.Push(mathOperator.CalculateFunc([]));
                // result = mathOperator.CalculateFunc([]).ConvertTo<decimal>();
                continue;
            }

            var operatorNumericCount = mathOperator.NumericCount;

            if (stack.Count < operatorNumericCount)
            {
                result = null;
                // throw new ArgumentException($"Math Expression Invalid. Insufficient parameters to operator \"{mathOperator.Name}\".");
            }

            bool containsNullArgument = false;
            List<object?> args = [];

            for (var j = 0; j < operatorNumericCount; j++)
            {
                object? val = stack.Pop();
                args.Add(val);
                containsNullArgument = containsNullArgument || val is null;
            }

            args.Reverse();

            containsNullArgument = mathOperator.Name switch
            {
                "if" => args[0] is null,
                "and" or "or" or "==" or "!=" => false,
                _ => containsNullArgument
            };
            // result = !containsNullArgument ? (mathOperator.CalculateFunc([.. args])).ConvertTo<decimal>() : 0.0m;

            stack.Push(!containsNullArgument ? mathOperator.CalculateFunc([.. args]) : null);
        }
        // result = 0;

        if (stack.Count != 0 && stack.Count <= 1)
        {
            result = stack.Pop();
            return true;
        }
        else
        {
            result = 0.0;
            return false;
        }
        // return true;

        //return stack.Count switch
        //{
        //    0 => false,
        //    > 1 => false,
        //    _ => true
        //};
        //return stack.Count switch
        //{
        //    0 => throw new InvalidOperationException($"Math Expression Invalid. Stack is unexpectedly empty."),
        //    > 1 => throw new InvalidOperationException($"Math Expression Invalid. Stack unexpectedly contains multiple items ({stack.Count}) items when it should contain only the final result."),
        //    _ => stack.Pop()
        //};
    }

    /// <summary>
    /// The EvaluateComma.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\,)""")]
    private static partial Regex EvaluateComma();

    /// <summary>
    /// The EvaluateCompareOperators.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\<\=|\>\=|\<|\>|le|ge|lt|gt)""")]
    private static partial Regex EvaluateCompareOperators();

    /// <summary>
    /// The EvaluateConditionalElse.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\:)""")]
    private static partial Regex EvaluateConditionalElse();

    /// <summary>
    /// The EvaluateConditionalStart.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\?)""")]
    private static partial Regex EvaluateConditionalStart();

    /// <summary>
    /// The EvaluateConstants.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\w+)""")]
    private static partial Regex EvaluateConstants();

    /// <summary>
    /// The EvaluateEqualityOperators.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(==|!=|eq|ne)""")]
    private static partial Regex EvaluateEqualityOperators();

    /// <summary>
    /// The EvaluateFunctionEnd.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\))""")]
    private static partial Regex EvaluateFunctionEnd();

    /// <summary>
    /// The EvaluateFunctionStart.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\w+)\(""")]
    private static partial Regex EvaluateFunctionStart();

    /// <summary>
    /// The EvaluateLogicalAndOperator.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\&\&|and)""")]
    private static partial Regex EvaluateLogicalAndOperator();

    /// <summary>
    /// The EvaluateLogicalOROperator.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\|\||or)""")]
    private static partial Regex EvaluateLogicalOROperator();

    /// <summary>
    /// The EvaluateNumberPattern.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\-?\d+\.\d+|\-?\d+)""")]
    private static partial Regex EvaluateNumberPattern();

    /// <summary>
    /// The EvaluateParenEnd.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\))""")]
    private static partial Regex EvaluateParenEnd();

    /// <summary>
    /// The EvaluateParenStart.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\()""")]
    private static partial Regex EvaluateParenStart();

    /// <summary>
    /// The EvaluatePowerOperator.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\^)""")]
    private static partial Regex EvaluatePowerOperator();

    /// <summary>
    /// The EvaluateProductOperators.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\*|\/|\%)""")]
    private static partial Regex EvaluateProductOperators();

    /// <summary>
    /// The EvaluateStringPattern.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^["]([^"]*)["]""")]
    private static partial Regex EvaluateStringPattern();

    /// <summary>
    /// The EvaluateSumOperators.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\+|\-)""")]
    private static partial Regex EvaluateSumOperators();

    /// <summary>
    /// The EvaluateUnaryOperators.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^(\-|\!)""")]
    private static partial Regex EvaluateUnaryOperators();

    /// <summary>
    /// The EvaluateWhitespace.
    /// </summary>
    /// <returns>The <see cref="Regex"/>.</returns>
    [GeneratedRegex("""^\s*""")]
    private static partial Regex EvaluateWhitespace();

    /// <summary>
    /// The ConvertToBoolean.
    /// </summary>
    /// <param name="b">The b<see cref="object"/>.</param>
    /// <returns>The <see cref="bool"/>.</returns>
    static bool ConvertToBoolean(object? b) => b switch
    {
        bool x => x,
        null => false,
        double doubleValue => doubleValue != 0 && !double.IsNaN(doubleValue),
        string stringValue => !string.IsNullOrEmpty(stringValue),
        _ => Convert.ToBoolean(b)
    };

    /// <summary>
    /// The ParseBinaryOperators.
    /// </summary>
    /// <param name="BinaryOperators">The BinaryOperators<see cref="Regex"/>.</param>
    /// <param name="ParseNext">The ParseNext<see cref="Func{bool}"/>.</param>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParseBinaryOperators(Regex BinaryOperators, Func<bool> ParseNext)
    {
        if (!ParseNext())
        {
            return false;
        }
        int index = this.ExpressionIndex;
        while (this.ParsePattern(BinaryOperators))
        {
            string _operator = this.PatternMatch.Groups[1].Value;
            if (BinaryMappingDictionary.TryGetValue(_operator, out var value))
            {
                _operator = value;
            }
            if (!ParseNext())
            {
                this.ExpressionIndex = index;
                return false;
            }
            this.RPN.Add(new MathToken(MathTokenType.Operator, _operator, null));
            index = this.ExpressionIndex;
        }
        return true;
    }

    /// <summary>
    /// The ParseCompare.
    /// </summary>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParseCompare() => this.ParseBinaryOperators(EvaluateCompareOperators(), this.ParseSum);

    /// <summary>
    /// The ParseConditional.
    /// </summary>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParseConditional()
    {
        if (!this.ParseLogicalOR())
        {
            return false;
        }

        if (!this.ParsePattern(EvaluateConditionalStart()))
        {
            return true;
        }

        if (!this.ParseLogicalOR())
        {
            return false;
        }

        if (!this.ParsePattern(EvaluateConditionalElse()))
        {
            return false;
        }

        if (!this.ParseLogicalOR())
        {
            return false;
        }

        this.RPN.Add(new MathToken(MathTokenType.Operator, "if", null));
        return true;
    }

    /// <summary>
    /// The ParseEquality.
    /// </summary>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParseEquality() => this.ParseBinaryOperators(EvaluateEqualityOperators(), this.ParseCompare);

    /// <summary>
    /// The ParseExpr.
    /// </summary>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParseExpr()
    {
        return this.ParseConditional();
    }

    /// <summary>
    /// The ParseExpression.
    /// </summary>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParseExpression()
    {
        this.ExpressionIndex = 0;
        this.RPN.Clear();
        return this.ParseExpr() && this.ExpressionIndex == this.Expression.Length;
    }

    /// <summary>
    /// The ParseFunction.
    /// </summary>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParseFunction()
    {
        int index = this.ExpressionIndex;
        if (!this.ParsePattern(EvaluateFunctionStart()))
        {
            return false;
        }

        string text = this.PatternMatch.Groups[0].Value;
        string functionName = this.PatternMatch.Groups[1].Value;

        if (!this.ParseExpr())
        {
            this.ExpressionIndex = index;
            return false;
        }

        while (this.ParsePattern(EvaluateComma()))
        {
            if (!this.ParseExpr())
            {
                this.ExpressionIndex = index;
                return false;
            }
            index = this.ExpressionIndex;
        }

        if (!this.ParsePattern(EvaluateFunctionEnd()))
        {
            this.ExpressionIndex = index;
            return false;
        }

        this.RPN.Add(new MathToken(MathTokenType.Operator, functionName, null));

        return true;
    }

    /// <summary>
    /// The ParseLogicalAnd.
    /// </summary>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParseLogicalAnd() => this.ParseBinaryOperators(EvaluateLogicalAndOperator(), this.ParseEquality);

    /// <summary>
    /// The ParseLogicalOR.
    /// </summary>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParseLogicalOR() => this.ParseBinaryOperators(EvaluateLogicalOROperator(), this.ParseLogicalAnd);

    /// <summary>
    /// The ParsePattern.
    /// </summary>
    /// <param name="regex">The regex<see cref="Regex"/>.</param>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParsePattern(Regex regex)
    {
        var whitespaceMatch = EvaluateWhitespace().Match(this.Expression[this.ExpressionIndex..]);
        if (whitespaceMatch.Success)
        {
            this.ExpressionIndex += whitespaceMatch.Length;
        }

        this.PatternMatch = regex.Match(this.Expression[this.ExpressionIndex..]);
        if (!this.PatternMatch.Success)
        {
            return false;
        }
        this.ExpressionIndex += this.PatternMatch.Length;

        whitespaceMatch = EvaluateWhitespace().Match(this.Expression[this.ExpressionIndex..]);
        if (whitespaceMatch.Success)
        {
            this.ExpressionIndex += whitespaceMatch.Length;
        }

        return true;
    }

    /// <summary>
    /// The ParsePower.
    /// </summary>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParsePower() => this.ParseBinaryOperators(EvaluatePowerOperator(), this.ParsePrimary);

    /// <summary>
    /// The ParsePrimary.
    /// </summary>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParsePrimary()
    {
        if (this.ParsePattern(EvaluateNumberPattern()))
        {
            string _number = this.PatternMatch.Groups[1].Value;
            this.RPN.Add(new MathToken(MathTokenType.Value, _number, double.Parse(_number)));
            return true;
        }

        if (this.ParsePattern(EvaluateStringPattern()))
        {
            string _string = this.PatternMatch.Groups[1].Value;
            this.RPN.Add(new MathToken(MathTokenType.Value, _string, _string));
            return true;
        }

        if (this.ParseFunction())
        {
            return true;
        }

        if (this.ParsePattern(EvaluateConstants()))
        {
            string _constant = this.PatternMatch.Groups[1].Value;
            this.RPN.Add(new MathToken(MathTokenType.Operator, _constant, null));
            return true;
        }

        int index = this.ExpressionIndex;
        if (this.ParsePattern(EvaluateParenStart()))
        {
            if (!this.ParseExpr())
            {
                this.ExpressionIndex = index;
                return false;
            }
            if (!this.ParsePattern(EvaluateParenEnd()))
            {
                this.ExpressionIndex = index;
                return false;
            }
            return true;
        }

        index = this.ExpressionIndex;
        if (this.ParsePattern(EvaluateUnaryOperators()))
        {
            string _operator = this.PatternMatch.Groups[1].Value;
            if (UnaryMappingDictionary.TryGetValue(_operator, out var value))
            {
                _operator = value;
            }
            if (!this.ParsePrimary())
            {
                this.ExpressionIndex = index;
                return false;
            }
            this.RPN.Add(new MathToken(MathTokenType.Operator, _operator, null));
            return true;
        }

        return false;
    }

    /// <summary>
    /// The ParseProduct.
    /// </summary>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParseProduct() => this.ParseBinaryOperators(EvaluateProductOperators(), this.ParsePower);

    /// <summary>
    /// The ParseSum.
    /// </summary>
    /// <returns>The <see cref="bool"/>.</returns>
    bool ParseSum() => this.ParseBinaryOperators(EvaluateSumOperators(), this.ParseProduct);

    #endregion
}

sealed record MathToken(MathTokenType Type, string Text, object? Value);
