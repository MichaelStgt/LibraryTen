#if WINDOWS
namespace LibraryTen.Core
{
    using Microsoft.Maui.Platform;
    using Microsoft.UI.Xaml.Controls;
    using Windows.UI.ViewManagement;

    internal partial class TextMeasurer : ITextMeasurer
    {
        // Todo: Check this. I think we would need to receive the desired FontSize instead of the width or height.
        public Size MeasureAvailableText(string text, float desiredFontSize)
        {
            // IFontManager? fontManager = textElement.FontManager;

            if (this.textBlock == null)
            {
                this.textBlock = new TextBlock();
            }

            this.textBlock.Text = text;
            this.textBlock.FontSize = desiredFontSize; // 150;
            //if (!double.IsNaN(textElement.FontSize))
            //{
            //    this.UpdateFontSize(textElement);
            //}

            //if (fontManager != null)
            //{
            //    var font = textElement.Font;
            //    this.textBlock.FontFamily = fontManager.GetFontFamily(font);
            //    this.textBlock.FontStyle = font.ToFontStyle();
            //    this.textBlock.FontWeight = font.ToFontWeight();
            //    this.textBlock.TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap;
            this.textBlock.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
            var size = new Size((float)this.textBlock.DesiredSize.Width, (float)this.textBlock.DesiredSize.Height);
            return size; //  new Size((float)this.textBlock.DesiredSize.Width, (float)this.textBlock.DesiredSize.Height);
            // }
            //else
            //{
            //    return new Size(0, 0);
            //}
        }

        private TextBlock? textBlock;

        internal static partial ITextMeasurer CreateTextMeasurer()
        {
            return new TextMeasurer();
        }

        /// <summary>
        /// This method returns the text's measured desired size.
        /// </summary>
        /// <param name="text">text</param>
        /// <param name="textSize">text size</param>
        /// <param name="attributes">attributes</param>
        /// <param name="fontFamily">font family</param>
        /// <returns>Measured size</returns>
        public Size MeasureText(string text, float textSize, FontAttributes attributes = FontAttributes.None, string? fontFamily = null)
        {
            if (this.textBlock == null)
            {
                this.textBlock = new TextBlock();
            }

            this.textBlock.Text = text;
            double fontSize = textSize > 0 ? textSize : 12;
            this.textBlock.FontSize = fontSize;
            this.textBlock.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
            return new Size((float)this.textBlock.DesiredSize.Width, (float)this.textBlock.DesiredSize.Height);
        }

        /// <summary>
        /// Measures the desired Size of the given TextElement.
        /// </summary>
        /// <param name="text">The text to display on the TextElement.</param>
        /// <param name="textElement">The <see cref="ITextElement" where to measure the size on./></param>
        /// <returns>Returns the desired Size of the </returns>
        public Size MeasureText(string text, ITextElement textElement)
        {
            IFontManager? fontManager = textElement.FontManager;
            if (this.textBlock == null)
            {
                this.textBlock = new TextBlock();
            }

            this.textBlock.Text = text;
            if (!double.IsNaN(textElement.FontSize))
            {
                this.UpdateFontSize(textElement);
            }
            var font = textElement.Font;
            if (fontManager != null)
            {
                this.textBlock.FontFamily = fontManager.GetFontFamily(font);
                this.textBlock.FontStyle = font.ToFontStyle();
                this.textBlock.FontWeight = font.ToFontWeight();
                this.textBlock.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
                return new Size((float)this.textBlock.DesiredSize.Width, (float)this.textBlock.DesiredSize.Height);
            }
            else
            {
                return new Size(0, 0);
            }
        }

        public Size MeasureText(string text, double width, ITextElement textElement)
        {
            IFontManager? fontManager = textElement.FontManager;

            if (this.textBlock == null)
            {
                this.textBlock = new TextBlock();
            }

            this.textBlock.Text = text;

            if (!double.IsNaN(textElement.FontSize))
            {
                this.UpdateFontSize(textElement);
            }

            if (fontManager != null)
            {
                var font = textElement.Font;
                this.textBlock.FontFamily = fontManager.GetFontFamily(font);
                this.textBlock.FontStyle = font.ToFontStyle();
                this.textBlock.FontWeight = font.ToFontWeight();
                this.textBlock.TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap;
                this.textBlock.Measure(new Windows.Foundation.Size(width, double.PositiveInfinity));
                return new Size((float)this.textBlock.DesiredSize.Width, (float)this.textBlock.DesiredSize.Height);
            }
            else
            {
                return new Size(0, 0);
            }
        }

        private void UpdateFontSize(ITextElement textElement)
        {
            var uiSettings = new UISettings();
            float fontScale = (float)uiSettings.TextScaleFactor;
            double fontSize = textElement.FontSize > 0 ? textElement.FontSize : 12;
            if (textElement.FontAutoScalingEnabled)
            {
                this.textBlock!.FontSize = fontSize * fontScale;
            }
            else
            {
                this.textBlock!.FontSize = fontSize;
            }
        }
    }

}
#endif