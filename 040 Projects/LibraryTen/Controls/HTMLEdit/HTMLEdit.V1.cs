// <copyright file="HTMLEdit.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Text;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Defines the <see cref="HTMLEdit" />.
    /// </summary>
    public partial class HTMLEdit : HybridWebView
    {
        #region Fields

        /// <summary>
        /// Defines the HTMLTextProperty.
        /// </summary>
        public static readonly BindableProperty HTMLTextProperty =
            BindableProperty.Create(
            nameof(HTMLText),
            typeof(string),
            typeof(HTMLEdit),
            defaultValue: string.Empty,
            propertyChanged: OnHTMLTextPropertyChanged);

        /// <summary>
        /// Defines the count.
        /// </summary>
        private int count = 0;

        //private void HTMLEdit_WebResourceRequested(object? sender, WebViewWebResourceRequestedEventArgs e)
        //{
        //    // throw new NotImplementedException();
        //    if (!e.Uri.ToString().Contains("nowhere/sample.png"))
        //    {
        //        return;
        //    }

        //    // Prevent the default behavior of the web view
        //    e.Handled = true;

        //    // Return the stream or task of stream that contains the content
        //    // NOTE: the method is NOT awaited, the WebView will continue to load the content
        //    e.SetResponse(200, "OK", "image/svg+xml", this.GetStreamAsync());
        //}

        //private async Task<Stream?> GetStreamAsync()
        //{
        //    return await FileSystem.OpenAppPackageFileAsync("dotnet_sub_light.svg");
        //    // return await FileSystem.OpenAppPackageFileAsync("dotnet_bot7.svg");
        //}

        /// <summary>
        /// Defines the rawMessage.
        /// </summary>
        private string rawMessage = string.Empty;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="HTMLEdit"/> class.
        /// </summary>
        public HTMLEdit()
        {
#if WINDOWS
            var userDataFolder = Path.Combine(FileSystem.AppDataDirectory, "WebView2");
            Environment.SetEnvironmentVariable("WEBVIEW2_USER_DATA_FOLDER", userDataFolder);
#endif

            this.SetInvokeJavaScriptTarget(this);
            this.RawMessageReceived += this.HTMLEdit_RawMessageReceived;
            this.DefaultFile = "HTMLEdit.html";

            if (false)
            {
                this.WebViewInitialized += async (s, e) =>
                {
                    this.Dispatcher.Dispatch(async () =>
                    {
                        this.HTMLText = "WebView Initialized";
                        this.SendRawMessage($"Hello from C#! #{count++}");
                        // await this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', 'WebViewInitialized')");
                    });
                };
            }
            // this.WebResourceRequested += this.HTMLEdit_WebResourceRequested;
            // this.SendRawMessage($"Hello from C#! #{count++}");


            //this.WebResourceRequested += async (s, e) =>
            //{
            //    // this.SendRawMessage($"Hello from C#! Handler WebResourceRequested");
            //    await this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', 'WebResourceRequested')");
            //};

            //this.HandlerChanged += async (s, e) =>
            //{
            //    if (this.Handler != null)
            //    {
            //        await this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', 'HandlerChanged')");
            //        // this.SendRawMessage($"Hello from C#! Handler changed");
            //    }
            //};

            //this.Loaded += async (s, e) =>
            //{
            //    // this.SendRawMessage($"Hello from C#! Loaded");
            //    await this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', 'Loaded')");

            //    // this.SendRawMessage($"Hello from C#! #{count++}");
            //};

            //this.WebViewInitialized += async (s, e) =>
            //{
            //    // this.SendRawMessage($"Hello from C#! Loaded");
            //    await this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', 'WebViewInitialized')");
            //};


        }

        //protected async override void OnBindingContextChanged()
        //{
        //    base.OnBindingContextChanged();
        //    await this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', 'OnBindingContextChanged')");
        //}
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the HTMLText.
        /// </summary>
        public string HTMLText
        {
            get
            {
                return (string)this.GetValue(HTMLTextProperty);
            }

            set
            {
                this.SetValue(HTMLTextProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The DoAsyncWork.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        public async Task DoAsyncWork()
        {
            Debug.WriteLine("DoAsyncWork");
            await Task.Delay(1000);
        }

        /// <summary>
        /// The DoAsyncWorkParams.
        /// </summary>
        /// <param name="i">The i<see cref="int"/>.</param>
        /// <param name="s">The s<see cref="string"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        public async Task DoAsyncWorkParams(int i, string s)
        {
            Debug.WriteLine($"DoAsyncWorkParams: {i}, {s}");
            await Task.Delay(1000);
        }

        /// <summary>
        /// The DoAsyncWorkParamsReturn.
        /// </summary>
        /// <param name="i">The i<see cref="int"/>.</param>
        /// <param name="s">The s<see cref="string"/>.</param>
        /// <returns>The <see cref="Task{SyncReturn}"/>.</returns>
        public async Task<SyncReturn> DoAsyncWorkParamsReturn(int i, string s)
        {
            Debug.WriteLine($"DoAsyncWorkParamsReturn: {i}, {s}");
            await Task.Delay(1000);
            return new SyncReturn
            {
                Message = "Hello from C#!" + s,
                Value = i
            };
        }

        /// <summary>
        /// The DoAsyncWorkReturn.
        /// </summary>
        /// <returns>The <see cref="Task{String}"/>.</returns>
        public async Task<String> DoAsyncWorkReturn()
        {
            Debug.WriteLine("DoAsyncWorkReturn");
            await Task.Delay(1000);
            return "Hello from C#!";
        }

        /// <summary>
        /// The DoSyncWork.
        /// </summary>
        public void DoSyncWork()
        {
            Debug.WriteLine("DoSyncWork");
        }

        /// <summary>
        /// The DoSyncWorkParams.
        /// </summary>
        /// <param name="i">The i<see cref="int"/>.</param>
        /// <param name="s">The s<see cref="string"/>.</param>
        public void DoSyncWorkParams(int i, string s)
        {
            Debug.WriteLine($"DoSyncWorkParams: {i}, {s}");
        }

        public void DoUpdateTextProperty(string parameterName, string s)
        {
            Debug.WriteLine($"DoSyncWorkParams: {s}");
            this.HTMLText = s;
        }

        public Task DoUpdateTextPropertyAsync(string parameterName, string s)
        {
            Debug.WriteLine($"DoSyncWorkParams: {s}");
            this.HTMLText = s;
            return Task.CompletedTask;
        }

        /// <summary>
        /// The DoSyncWorkParamsReturn.
        /// </summary>
        /// <param name="i">The i<see cref="int"/>.</param>
        /// <param name="s">The s<see cref="string"/>.</param>
        /// <returns>The <see cref="SyncReturn"/>.</returns>
        public SyncReturn DoSyncWorkParamsReturn(int i, string s)
        {
            Debug.WriteLine($"DoSyncWorkParamReturn: {i}, {s}");
            return new SyncReturn
            {
                Message = "Hello from C#!" + s,
                Value = i
            };
        }

        /// <summary>
        /// The DoSyncWorkReturn.
        /// </summary>
        /// <returns>The <see cref="string"/>.</returns>
        public string DoSyncWorkReturn()
        {
            Debug.WriteLine("DoSyncWorkReturn");
            return "Hello from C#!";
        }

        /// <summary>
        /// The OnParentSet.
        /// </summary>
        protected async override void OnParentSet()
        {
            base.OnParentSet();
            if (this.Parent != null)
            {
                // await this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', '{this.HTMLText}')");
                // await this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', 'this should be the hardcoded initial text')");

                // this.OnInvokeJSMethodButtonClicked();
                // this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', ' {this.HTMLText}')").ConfigureAwait(false);
                // this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', '{"this.HTMLText"}')").ConfigureAwait(false);
            }
        }

        /// <summary>
        /// The OnHTMLTextPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnHTMLTextPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            HTMLEdit declaringType = (HTMLEdit)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnHTMLTextPropertyChanged((string)oldValue, (string)newValue);
                }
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
                    await this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', '{this.HTMLText}')");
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
        /// The OnHTMLTextPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string" />.</param>
        /// <param name="newValue">The newValue<see cref="string" />.</param>
        private async void OnHTMLTextPropertyChanged(string oldValue, string newValue)
        {
            // var result = await this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', ' {this.HTMLText}')").ConfigureAwait(false);
            // await this.EvaluateJavaScriptAsync($"InitialContent('TextAreaContent', '{newValue}')");
        }

        /// <summary>
        /// The OnInvokeJSMethodButtonClicked.
        /// </summary>
        private async void OnInvokeJSMethodButtonClicked()
        {
            string statusResult = string.Empty;
            double x = 123d;
            double y = 321d;
        }

        #endregion
    }
}
