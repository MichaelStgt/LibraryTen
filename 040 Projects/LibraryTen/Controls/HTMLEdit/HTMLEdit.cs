// <copyright file="HTMLEdit.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using LibraryTen.Extensions;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    /// <summary>
    /// Defines the <see cref="HTMLEdit" />.
    /// </summary>
    public partial class HTMLEdit : ContentView // : HybridWebView
    {
        #region Fields

        /// <summary>
        /// Defines the hybridWebView.
        /// </summary>
        public HybridWebView hybridWebView = new HybridWebView();

        /// <summary>
        /// Defines the ContentContainer.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private Grid? ContentContainer;

        /// <summary>
        /// Defines the horizontalStackLayout.
        /// </summary>
        private HorizontalStackLayout? horizontalStackLayout;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="HTMLEdit"/> class.
        /// </summary>
        public HTMLEdit()
        {
            this.InitializeComponent();

#if WINDOWS
            var userDataFolder = Path.Combine(FileSystem.AppDataDirectory, "WebView2");
            Environment.SetEnvironmentVariable("WEBVIEW2_USER_DATA_FOLDER", userDataFolder);
#endif

            this.hybridWebView.SetInvokeJavaScriptTarget(this);
            this.hybridWebView.RawMessageReceived += this.HTMLEdit_RawMessageReceived;
            this.hybridWebView.DefaultFile = "HTMLEdit.html";
        }

        #endregion

        #region Methods

        /// <summary>
        /// The ApplyFormat.
        /// </summary>
        /// <param name="command">The command<see cref="string"/>.</param>
        /// <param name="showUI">The showUI<see cref="bool"/>.</param>
        /// <param name="options">The options<see cref="string"/>.</param>
        public async void ApplyFormat(string command, bool showUI = false, string options = "undefined")
        {
            var isSupported = await this.Supported(command);

            if (isSupported == false)
            {
                return;
            }

            string? asyncNewText = await this.hybridWebView.InvokeJavaScriptAsync<string>(
                "ApplyFormatAndReturnText", // JavaScript method name
                HybridSampleJSContext.Default.String, // JSON serialization info for return type
                [command, showUI, options], // Parameter values
                [HybridSampleJSContext.Default.String, HybridSampleJSContext.Default.Boolean, HybridSampleJSContext.Default.String]); // JSON serialization info for each parameter

            if (asyncNewText is null)
            {
                Debug.WriteLine("Something went wrong");

                // statusResult += Environment.NewLine + $"Received no result for operation.";
            }
            else
            {
                if (asyncNewText == "Error")
                {
                    Debug.WriteLine("Command not supported");
                    return;
                }
                this.HTMLText = asyncNewText;
                Debug.WriteLine($"Received result from JavaScript method: {asyncNewText}");
                // statusResult += Environment.NewLine + $"Received result from JavaScript method: {string.Join(",", asyncResult)}";
                // statusResult = asyncResult.ToString();
            }
        }

        /// <summary>
        /// The DoUpdateTextPropertyAsync.
        /// </summary>
        /// <param name="parameterName">The parameterName<see cref="string"/>.</param>
        /// <param name="s">The s<see cref="string"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        public async Task DoUpdateTextPropertyAsync(string parameterName, string s)
        {
            Debug.WriteLine($"DoSyncWorkParams: {s}");
            this.HTMLText = s;
            await Task.Delay(50);
        }

        /// <summary>
        /// The CreateButton.
        /// </summary>
        /// <param name="cm">The cm<see cref="CommandMapping"/>.</param>
        /// <returns>The <see cref="ImageButton"/>.</returns>
        internal ImageButton CreateButton(CommandMapping cm)
        {
            FontImageSource boldImageSource = new FontImageSource
            {
                FontFamily = LibraryTen.Resources.MaterialSymbols.FontFamily, // Ensure this font family is defined in your project
                Glyph = cm.Glyph, // Unicode for eye icon in MaterialDesignIcons
                Size = 24,
                Color = ApplicationExtensions.AppThemeColor(Colors.Black, Colors.WhiteSmoke),
                // Color = Colors.Gray
            };

            System.Windows.Input.ICommand ApplyFormatCommand = new Command<string>((param) =>
            {
                this.ApplyFormat(cm.Command, false, cm.Options);
            });

            // boldImageSource.SetAppThemeColor(FontImageSource.ColorProperty, Colors.Black, Colors.WhiteSmoke);

            ImageButton boldImageButton = new ImageButton
            {
                Source = boldImageSource,
                // BackgroundColor = Colors.Transparent,
                BorderColor = ApplicationExtensions.AppThemeColor(Colors.DarkGray, Colors.LightGray),
                // BorderColor = Colors.Red,
                CornerRadius = 2,
                BorderWidth = 1,
                Command = ApplyFormatCommand,
                Aspect = Aspect.AspectFit,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                Padding = 0,
                Margin = new Thickness(2, 0),
                HeightRequest = 24,
                WidthRequest = 24
            };
            //boldImageButton.Clicked += (s, e) =>
            //{
            //    this.ApplyFormat("bold");
            //    this.ApplyFormat("blabliblu");
            //};

            return boldImageButton;
        }

        /// <summary>
        /// The OnParentSet.
        /// </summary>
        protected async override void OnParentSet()
        {
            base.OnParentSet();
            if (this.Parent != null)
            {
                // This stays here for future usage, if needed to trigger something when the Parent is set. Currently, it is not needed.
            }
        }

        /// <summary>
        /// The HTMLEdit_RawMessageReceived.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="HybridWebViewRawMessageReceivedEventArgs"/>.</param>
        private void HTMLEdit_RawMessageReceived(object? sender, HybridWebViewRawMessageReceivedEventArgs e)
        {
            this.Dispatcher.Dispatch(async () =>
            {
                if (e.Message == "#Initialize#")
                {
                    // await this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', '{this.HTMLText}')");
                    await this.hybridWebView.EvaluateJavaScriptAsync($"InitialContent('{this.HTMLText}')");
                }
                else
                {
                    // this.rawMessage/*.Text*/ += Environment.NewLine + e.Message;
                    // this.HTMLText += Environment.NewLine + e.Message;
                    this.HTMLText = e.Message;
                }
            });
        }

        /// <summary>
        /// The InitializeComponent.
        /// </summary>
        private void InitializeComponent()
        {
            this.Background = Colors.Transparent;
            // this.ContentContainer = new Grid { ColumnSpacing = this.ColumnSpacing, RowSpacing = this.RowSpacing };
            this.ContentContainer = new Grid { ColumnSpacing = 0.0d, RowSpacing = 0.0d };

            this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });

            this.ContentContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            this.ContentContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
            this.ContentContainer.Add(this.hybridWebView, 0, 1);

            this.horizontalStackLayout = new HorizontalStackLayout { Spacing = 0.0d };
            var y = new List<CommandMapping>
            {
                new CommandMapping("bold", LibraryTen.Resources.MaterialSymbols.Format_bold),
                new CommandMapping("italic", LibraryTen.Resources.MaterialSymbols.Format_italic),
                new CommandMapping("underline", LibraryTen.Resources.MaterialSymbols.Format_underlined),
                new CommandMapping("strikethrough", LibraryTen.Resources.MaterialSymbols.Format_strikethrough),
                new CommandMapping("backColor", LibraryTen.Resources.MaterialSymbols.Background_dot_small),
                new CommandMapping("createLink", LibraryTen.Resources.MaterialSymbols.Link, "https://developer.mozilla.org/en-US/docs/Web/API/Document/execCommand#createlink"),
                new CommandMapping("copy", LibraryTen.Resources.MaterialSymbols.Content_copy),
                new CommandMapping("cut", LibraryTen.Resources.MaterialSymbols.Content_cut),
                //new CommandMapping("defaultParagraphSeparator", LibraryTen.Resources.MaterialSymbols.Format_paragraph_spacing_default),
                new CommandMapping("delete", LibraryTen.Resources.MaterialSymbols.Delete),
                //new CommandMapping("fontName", LibraryTen.Resources.MaterialSymbols.Format_font),
                //new CommandMapping("fontSize", LibraryTen.Resources.MaterialSymbols.Format_size),
                //new CommandMapping("foreColor", LibraryTen.Resources.MaterialSymbols.Format_color_text),
                //new CommandMapping("formatBlock", LibraryTen.Resources.MaterialSymbols.Format_paragraph_spacing_default),
                //new CommandMapping("forwardDelete", LibraryTen.Resources.MaterialSymbols.Delete_outline, "undefined"),
                //new CommandMapping("insertHorizontalRule", LibraryTen.Resources.MaterialSymbols.Horizontal_rule, "undefined"),
                //new CommandMapping("insertHTML", LibraryTen.Resources.MaterialSymbols.Code, "undefined"),
                //new CommandMapping("insertImage", LibraryTen.Resources.MaterialSymbols.Image, "undefined"),
                //new CommandMapping("insertLineBreak", LibraryTen.Resources.MaterialSymbols.Line_axis, "undefined"),
                //new CommandMapping("insertOrderedList", LibraryTen.Resources.MaterialSymbols.Format_list_numbered, "undefined"),
                //new CommandMapping("insertParagraph", LibraryTen.Resources.MaterialSymbols.Format_paragraph_spacing_default, "undefined"),
                //new CommandMapping("insertText", LibraryTen.Resources.MaterialSymbols.Text_fields, "undefined"),
                //new CommandMapping("insertUnorderedList", LibraryTen.Resources.MaterialSymbols.Format_list_bulleted, "undefined"),
                //new CommandMapping("justifyCenter", LibraryTen.Resources.MaterialSymbols.Format_align_center, "undefined"),
                //new CommandMapping("justifyFull", LibraryTen.Resources.MaterialSymbols.Format_align_justify, "undefined"),
                //new CommandMapping("justifyLeft", LibraryTen.Resources.MaterialSymbols.Format_align_left, "undefined"),
                //new CommandMapping("justifyRight", LibraryTen.Resources.MaterialSymbols.Format_align_right, "undefined"),
            };

            //var x = new List<string> 
            //    { 

            //        "fontName",
            //        "fontSize",
            //        "foreColor",
            //        "formatBlock",
            //        "forwardDelete",
            //        "insertHorizontalRule",
            //        "insertHTML",
            //        "insertImage",
            //        "insertLineBreak",
            //        "insertOrderedList",
            //        "insertParagraph",
            //        "insertText",
            //        "insertUnorderedList",
            //        "justifyCenter",
            //        "justifyFull",
            //        "justifyLeft",
            //        "justifyRight",
            //        "outdent",
            //        "paste",
            //        "redo",
            //        "selectAll",
            //        "strikethrough",
            //        "styleWithCss",
            //        "subscript",
            //        "superscript",
            //        "undo",
            //        "unlink",
            //        "useCSS",
            //    };

            //this.horizontalStackLayout.Background = Colors.Transparent;

            //var c = ApplicationExtensions.AppThemeColor(Colors.Black, Colors.WhiteSmoke);

            //FontImageSource boldImageSource = new FontImageSource
            //{
            //    FontFamily = LibraryTen.Resources.MaterialSymbols.FontFamily, // Ensure this font family is defined in your project
            //    Glyph = LibraryTen.Resources.MaterialSymbols.Format_bold, // Unicode for eye icon in MaterialDesignIcons
            //    Size = 24,
            //    Color = ApplicationExtensions.AppThemeColor(Colors.Black, Colors.WhiteSmoke),
            //    // Color = Colors.Gray
            //};

            //// boldImageSource.SetAppThemeColor(FontImageSource.ColorProperty, Colors.Black, Colors.WhiteSmoke);

            //ImageButton boldImageButton = new ImageButton
            //{
            //    Source = boldImageSource,
            //    // BackgroundColor = Colors.Transparent,
            //    BorderColor = ApplicationExtensions.AppThemeColor(Colors.DarkGray, Colors.LightGray),
            //    CornerRadius = 2,
            //    BorderWidth = 1,
            //    Aspect = Aspect.AspectFit,
            //    VerticalOptions = LayoutOptions.Center,
            //    HorizontalOptions = LayoutOptions.Center,
            //    Padding = 0,
            //    Margin = new Thickness(2, 0),
            //    HeightRequest = 24,
            //    WidthRequest = 24
            //};
            //boldImageButton.Clicked += (s, e) =>
            //{
            //    this.ApplyFormat("bold");
            //    this.ApplyFormat("blabliblu");
            //};

            //Button boldButton = new Button { Text = "Bold" };
            //boldButton.Clicked += (s, e) =>
            //{
            //    this.ApplyFormat("bold");

            //    this.ApplyFormat("blabliblu");
            //};
            //Button italicButton = new Button { Text = "Italic" };
            //italicButton.Clicked += (s, e) =>
            //{
            //    this.ApplyFormat("italic");
            //};

            // this.horizontalStackLayout?.Add(boldButton);
            // this.horizontalStackLayout?.Add(boldImageButton);
            //this.horizontalStackLayout?.Add(italicButton);
            //this.horizontalStackLayout?.Add(this.CreateButton("bold", LibraryTen.Resources.MaterialSymbols.Format_bold));
            //this.horizontalStackLayout?.Add(this.CreateButton("italic", LibraryTen.Resources.MaterialSymbols.Format_italic));

            foreach (CommandMapping s in y)
            {
                this.horizontalStackLayout?.Add(this.CreateButton(s));
            }

            this.ContentContainer.Add(this.horizontalStackLayout, 0, 0);
            this.Content = this.ContentContainer;
        }

        /// <summary>
        /// The Supported.
        /// </summary>
        /// <param name="command">The command<see cref="string"/>.</param>
        /// <returns>The <see cref="Task{bool}"/>.</returns>
        private async Task<bool> Supported(string command)
        {
            bool? asyncResult = await this.hybridWebView.InvokeJavaScriptAsync<bool>(
                "Supported",                                            // JavaScript method name
                HybridSampleJSContext.Default.Boolean,                  // JSON serialization info for return type
                [command],                                              // Parameter values
                [HybridSampleJSContext.Default.String]);                // JSON serialization info for each parameter

            if (asyncResult is null || asyncResult == false)
            {
                return false;
            }
            else
            {
                // Debug.WriteLine($"Received result from JavaScript method: {asyncResult}");
                return true;
            }
        }

        #endregion
    }

    /// <summary>
    /// Defines the <see cref="HTMLEdit" />.
    /// </summary>
    internal class CommandMapping
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandMapping"/> class.
        /// </summary>
        /// <param name="command">The command<see cref="string"/>.</param>
        /// <param name="glyph">The glyph<see cref="string"/>.</param>
        /// <param name="options">The options<see cref="string"/>.</param>
        public CommandMapping(string command, string glyph, string options = "undefined")
        {
            this.Command = command;
            this.Glyph = glyph;
            this.Options = options;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Command.
        /// </summary>
        public string Command
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Glyph.
        /// </summary>
        public string Glyph
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Options.
        /// </summary>
        public string Options
        {
            get; set;
        }

        #endregion
    }
}
