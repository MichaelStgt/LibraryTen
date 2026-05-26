// <copyright file="OperatorPrecedence.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.ExpressionEvaluator;

/// <summary>
/// Precedence for Math Operator
/// </summary>
public enum OperatorPrecedence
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
