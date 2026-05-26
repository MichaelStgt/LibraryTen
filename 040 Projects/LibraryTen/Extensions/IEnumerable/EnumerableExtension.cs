// <copyright file="EnumerableExtension.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public static class EnumerableExtension
    {
        extension(IEnumerable<double>? source)
        {
            public double MedianX()
            {
                if (source is null || !source.Any())
                {
                    throw new InvalidOperationException("Cannot compute median for a null or empty set.");
                }

                var sortedList =
                    source.OrderBy(number => number).ToList();

                int itemIndex = sortedList.Count / 2;

                if (sortedList.Count % 2 == 0)
                {
                    // Even number of items.
                    return (sortedList[itemIndex] + sortedList[itemIndex - 1]) / 2;
                }
                else
                {
                    // Odd number of items.
                    return sortedList[itemIndex];
                }
            }
        }

        extension(IEnumerable<int> source)
        {
            public double MedianX() =>
                (from number in source select (double)number).Median();
        }

        extension<T>(IEnumerable<T> source)
        {
            public double MedianX(Func<T, double> selector) =>
                (from num in source select selector(num)).MedianX();

            public IEnumerable<T> AlternateElementsX()
            {
                int index = 0;
                foreach (T element in source)
                {
                    if (index % 2 == 0)
                    {
                        yield return element;
                    }

                    index++;
                }
            }
        }
    }
}
