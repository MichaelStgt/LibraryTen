// <copyright file="MathOperator.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.ExpressionEvaluator
{
	/// <summary>
	/// Math Operator
	/// </summary>
	public sealed class MathOperator
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="MathOperator"/> class.
		/// </summary>
		/// <param name="name">Name</param>
		/// <param name="numericCount">Value of Numerals</param>
		/// <param name="precedence">Math Operator Preference</param>
		/// <param name="calculateFunc">Calculation Function</param>
		public MathOperator(
		string name,
		int numericCount,
		OperatorPrecedence precedence,
		Func<decimal[], decimal> calculateFunc)
		{
			this.Name = name;
			this.CalculateFunc = calculateFunc;
			this.Precedence = precedence;
			this.NumericCount = numericCount;
		}

		//public MathOperator(
		//    string name,
		//    int numericCount,
		//    OperatorPrecedence precedence,
		//    Func<decimal[], decimal, decimal> calculateFunc)
		//{
		//    this.Name = name;
		//    this.CalculateFunc2 = calculateFunc;
		//    this.Precedence = precedence;
		//    this.NumericCount = numericCount;
		//}

		/// <summary>
		/// Gets the name
		/// </summary>
		public string Name
		{
			get;
		}

		/// <summary>
		/// Gets the number of Numerals
		/// </summary>
		public int NumericCount
		{
			get;
		}

		/// <summary>
		/// Gets a math Operator Precedence
		/// </summary>
		public OperatorPrecedence Precedence
		{
			get;
		}

		/// <summary>
		/// Gets the calculation Function
		/// </summary>
		public Func<decimal[], decimal> CalculateFunc
		{
			get;
		}

		//public Func<decimal[], decimal, decimal> CalculateFunc2
		//{
		//    get;
		//}
	}
}