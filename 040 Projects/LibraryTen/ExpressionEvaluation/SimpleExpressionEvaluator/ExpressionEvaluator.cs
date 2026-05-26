// <copyright file="ExpressionEvaluator.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.ExpressionEvaluator
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;

    /// <summary>
    /// The expression evaluator.
    /// </summary>
    [Obsolete("Use the MathExpression from the Community Toolkit")]
    public class ExpressionEvaluator : DynamicObject
    {
        /// <summary>
        /// The expression stack.
        /// </summary>
        private readonly Stack<Expression> expressionStack = new Stack<Expression>();

        /// <summary>
        /// The operator stack.
        /// </summary>
        private readonly Stack<Symbol> operatorStack = new Stack<Symbol>();

        /// <summary>
        /// The parameters.
        /// </summary>
        private readonly List<string> parameters = new List<string>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpressionEvaluator"/> class using <see cref="CultureInfo.InvariantCulture" />.
        /// </summary>
        public ExpressionEvaluator()
            : this(CultureInfo.InvariantCulture)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpressionEvaluator"/> class, using specified culture info.
        /// </summary>
        /// <param name="culture">Culture to use for parsing decimal numbers</param>
        public ExpressionEvaluator(CultureInfo culture)
        {
            this.Culture = culture;
        }

        /// <summary>
        /// Gets or sets the current culture used by <see cref="ExpressionEvaluator"></see> when parsing displayList into numbers
        /// </summary>
        public CultureInfo Culture
        {
            get; set;
        }

        /// <summary>
        /// Compiles the Func.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns><![CDATA[Func<object, decimal>]]></returns>
        public Func<object, decimal> Compile(string expression)
        {
            var compiled = this.Parse(expression);

            Func<List<string>, Func<object, decimal>> curriedResult = list => argument =>
            {
                var arguments = this.ParseArguments(argument);
                return this.Execute(compiled, arguments, list);
            };

            var result = curriedResult(this.parameters.ToList());

            return result;
        }

        /// <summary>
        /// Evaluates and calculates the given expression.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <param name="argument">The argument.</param>
        /// <returns>A decimal.</returns>
        public decimal Evaluate(string expression, object? argument = default)
        {
            var arguments = this.ParseArguments(argument);
            var result = this.Evaluate(expression, arguments);
            return result;
            // return Evaluate(expression, arguments);
        }

        // public override bool TryInvokeMember(InvokeMemberBinder binder, object?[]? args, out object? result)
        // {
        //    return base.TryInvokeMember(binder, args, out result);
        // }

        /// <summary>
        /// Try invoke member.
        /// </summary>
        /// <param name="binder">The binder.</param>
        /// <param name="args">The args.</param>
        /// <param name="result">The result.</param>
        /// <exception cref="ArgumentException">Argument names missing.</exception>
        /// <returns>A bool.</returns>
        public override bool TryInvokeMember(InvokeMemberBinder binder, object?[]? args, out object? result)
        {
            if (binder.Name != nameof(this.Evaluate))
            {
                return base.TryInvokeMember(binder, args, out result);
            }

            // if (!(args[0] is string))
            if (!(args?[0] is string))
            {
                throw new ArgumentException("No expression specified for parsing");
            }

            // args will contain expression and arguments,
            // ArgumentNames will contain only named arguments
            if (args.Length != binder.CallInfo.ArgumentNames.Count + 1)
            {
                throw new ArgumentException("Argument names missing.");
            }

            var arguments = new Dictionary<string, decimal>();

            for (int i = 0; i < binder.CallInfo.ArgumentNames.Count; i++)
            {
                if (this.IsNumeric(args[i + 1].GetType()))
                {
                    arguments.Add(binder.CallInfo.ArgumentNames[i], Convert.ToDecimal(args[i + 1]));
                }
            }

            result = this.Evaluate((string)args[0], arguments);

            return true;
        }

        /// <summary>
        /// Parses the Func.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <exception cref="ArgumentException">Encountered invalid character.</exception>
        /// <returns><![CDATA[Func<decimal[], decimal>]]></returns>
        private Func<decimal[], decimal> Parse(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                return s => 0;
            }

            var arrayParameter = Expression.Parameter(typeof(decimal[]), "args");

            this.parameters.Clear();
            this.operatorStack.Clear();
            this.expressionStack.Clear();

            using (var reader = new StringReader(expression))
            {
                int peek;
                while ((peek = reader.Peek()) > -1)
                {
                    var next = (char)peek;

                    if (char.IsDigit(next))
                    {
                        this.expressionStack.Push(this.ReadOperand(reader));
                        continue;
                    }

                    if (char.IsLetter(next))
                    {
                        this.expressionStack.Push(this.ReadParameter(reader, arrayParameter));
                        continue;
                    }

                    if (Operation.IsDefined(next))
                    {
                        if (next == '-' && this.expressionStack.Count == 0)
                        {
                            reader.Read();
                            this.operatorStack.Push(Operation.UnaryMinus);
                            continue;
                        }

                        var currentOperation = this.ReadOperation(reader);

                        this.EvaluateWhile(() => this.operatorStack.Count > 0 && this.operatorStack.Peek() != Parentheses.Left &&
                            currentOperation.Precedence <= ((Operation)this.operatorStack.Peek()).Precedence);

                        this.operatorStack.Push(currentOperation);
                        continue;
                    }

                    if (next == '(')
                    {
                        reader.Read();
                        this.operatorStack.Push(Parentheses.Left);

                        if (reader.Peek() == '-')
                        {
                            reader.Read();
                            this.operatorStack.Push(Operation.UnaryMinus);
                        }

                        continue;
                    }

                    if (next == ')')
                    {
                        reader.Read();
                        this.EvaluateWhile(() => this.operatorStack.Count > 0 && this.operatorStack.Peek() != Parentheses.Left);
                        this.operatorStack.Pop();
                        continue;
                    }

                    if (next == ' ')
                    {
                        reader.Read();
                    }
                    else
                    {
                        throw new ArgumentException($"Encountered invalid character {next}", nameof(expression));
                    }
                }
            }

            this.EvaluateWhile(() => this.operatorStack.Count > 0);

            var lambda = Expression.Lambda<Func<decimal[], decimal>>(this.expressionStack.Pop(), arrayParameter);
            var compiled = lambda.Compile();
            return compiled;
        }

        /// <summary>
        /// Parses the arguments.
        /// </summary>
        /// <param name="argument">The argument.</param>
        /// <returns><![CDATA[Dictionary<string, decimal>]]></returns>
        private Dictionary<string, decimal> ParseArguments(object? argument)
        {
            if (argument == null)
            {
                return new Dictionary<string, decimal>();
            }

            var argumentType = argument.GetType();

            var properties = argumentType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanRead && this.IsNumeric(p.PropertyType));

            var arguments = properties.ToDictionary(
                property => property.Name,
                property => Convert.ToDecimal(property.GetValue(argument, null)));

            return arguments;
        }

        /// <summary>
        /// Parses and Executes the the given Expression with a dictiony as arguments
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <param name="arguments">The arguments.</param>
        /// <returns>A decimal.</returns>
        private decimal Evaluate(string expression, Dictionary<string, decimal> arguments)
        {
            var compiled = this.Parse(expression);

            return this.Execute(compiled, arguments, this.parameters);
        }

        /// <summary>
        /// Executes the compiled (calculation) with the given arguments and parameters.
        /// </summary>
        /// <param name="compiled">The compiled.</param>
        /// <param name="arguments">The arguments.</param>
        /// <param name="parameters">The parameters.</param>
        /// <exception cref="ArgumentException">Parameter and argument count is not valid.</exception>
        /// <returns>A decimal.</returns>
        private decimal Execute(Func<decimal[], decimal> compiled, Dictionary<string, decimal> arguments, List<string> parameters)
        {
            arguments = arguments ?? new Dictionary<string, decimal>();

            if (parameters.Count != arguments.Count)
            {
                throw new ArgumentException($"Expression contains {parameters.Count} parameters but got {arguments.Count} arguments");
            }

            var missingParameters = parameters.Where(p => !arguments.ContainsKey(p)).ToList();

            if (missingParameters.Any())
            {
                throw new ArgumentException("No values provided for parameters: " + string.Join(",", missingParameters));
            }

            var values = parameters.Select(parameter => arguments[parameter]).ToArray();

            return compiled(values);
        }

        /// <summary>
        /// Evaluates the while.
        /// </summary>
        /// <param name="condition">The condition.</param>
        private void EvaluateWhile(Func<bool> condition)
        {
            while (condition())
            {
                var operation = (Operation)this.operatorStack.Pop();

                var expressions = new Expression[operation.NumberOfOperands];
                for (var i = operation.NumberOfOperands - 1; i >= 0; i--)
                {
                    expressions[i] = this.expressionStack.Pop();
                }

                this.expressionStack.Push(operation.Apply(expressions));
            }
        }

        /// <summary>
        /// Reads the operand.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <returns>An Expression.</returns>
        private Expression ReadOperand(TextReader reader)
        {
            var decimalSeparator = this.Culture.NumberFormat.NumberDecimalSeparator[0];
            var groupSeparator = this.Culture.NumberFormat.NumberGroupSeparator[0];

            var operand = string.Empty;

            int peek;

            while ((peek = reader.Peek()) > -1)
            {
                var next = (char)peek;

                if (char.IsDigit(next) || next == decimalSeparator || next == groupSeparator)
                {
                    reader.Read();
                    operand += next;
                }
                else
                {
                    break;
                }
            }

            return Expression.Constant(decimal.Parse(operand, this.Culture));
        }

        /// <summary>
        /// Reads the operation.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <returns>An Operation.</returns>
        private Operation ReadOperation(TextReader reader)
        {
            var operation = (char)reader.Read();
            return (Operation)operation;
        }

        /// <summary>
        /// Reads the parameter.
        /// </summary>
        /// <param name="reader">The reader.</param>
        /// <param name="arrayParameter">The array parameter.</param>
        /// <returns>An Expression.</returns>
        private Expression ReadParameter(TextReader reader, Expression arrayParameter)
        {
            var parameter = string.Empty;

            int peek;

            while ((peek = reader.Peek()) > -1)
            {
                var next = (char)peek;

                if (char.IsLetter(next))
                {
                    reader.Read();
                    parameter += next;
                }
                else
                {
                    break;
                }
            }

            if (!this.parameters.Contains(parameter))
            {
                this.parameters.Add(parameter);
            }

            return Expression.ArrayIndex(arrayParameter, Expression.Constant(this.parameters.IndexOf(parameter)));
        }

        /// <summary>
        /// Checks if is numeric.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>A bool.</returns>
        private bool IsNumeric(Type type)
        {
            switch (Type.GetTypeCode(type))
            {
                case TypeCode.SByte:
                case TypeCode.Byte:
                case TypeCode.Int16:
                case TypeCode.UInt16:
                case TypeCode.Int32:
                case TypeCode.UInt32:
                case TypeCode.Int64:
                case TypeCode.UInt64:
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                    return true;
            }

            return false;
        }
    }
}