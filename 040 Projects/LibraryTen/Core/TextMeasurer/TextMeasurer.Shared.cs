// <copyright file="TextMeasurer.Shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core
{
#if !ANDROID && !WINDOWS && !IOS && !MACCATALYST

    internal partial class TextMeasurer : ITextMeasurer
    {
        public Size MeasureText(string text, float textSize, FontAttributes attributes = FontAttributes.None, string? fontFamily = null)
        {
            throw new NotImplementedException();
        }

        public Size MeasureText(string text, ITextElement textElement)
        {
            throw new NotImplementedException();
        }

        internal static partial ITextMeasurer CreateTextMeasurer()
        {
            throw new NotImplementedException();
        }

        public Size MeasureText(string text, double width, ITextElement textElement)
        {
            throw new NotImplementedException();
        }

        public Size MeasureAvailableText(string text, float desiredFontSize)
        {
            throw new NotImplementedException();
        }
    }
#endif
}
