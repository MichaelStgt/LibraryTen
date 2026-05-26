// <copyright file="MathOperatorPrecedence.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2023.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.ExpressionEvaluator;

/// <summary>
/// Precedence for Math Operator
/// </summary>
public enum MathOperatorPrecedence
{
    /// <summary>Lowest</summary>
    Lowest,

    /// <summary>Low</summary>
    Low,

    /// <summary>Medium</summary>
    Medium,

    /// <summary>High</summary>
    High,

    /// <summary>Constant</summary>
    Constant,
}
