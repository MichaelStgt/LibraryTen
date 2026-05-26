// <copyright file="MathOperator.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2023.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.ExpressionEvaluator;

/// <summary>
/// Math Operator
/// </summary>
public sealed class MathOperator
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MathOperator"/> class.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="numericCount">Number of Numerals</param>
    /// <param name="precedence">Math Operator Preference</param>
    /// <param name="calculateFunc">Calculation Function</param>
    public MathOperator(
        string name,
        int numericCount,
        MathOperatorPrecedence precedence,
        Func<double[], double> calculateFunc)
    {
        this.Name = name;
        this.CalculateFunc = calculateFunc;
        this.Precedence = precedence;
        this.NumericCount = numericCount;
    }

    /// <summary>
    /// Gets the Name
    /// </summary>
    public string Name
    {
        get;
    }

    /// <summary>
    /// Gets the Number of Numerals
    /// </summary>
    public int NumericCount
    {
        get;
    }

    /// <summary>
    /// Gets the math Operator Precedence
    /// </summary>
    public MathOperatorPrecedence Precedence
    {
        get;
    }

    /// <summary>
    /// Gets the Calculation Function
    /// </summary>
    public Func<double[], double> CalculateFunc
    {
        get;
    }
}