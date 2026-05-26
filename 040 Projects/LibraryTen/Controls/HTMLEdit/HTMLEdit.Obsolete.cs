namespace LibraryTen.Controls
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Text;
    using System.Threading.Tasks;

    public partial class HTMLEdit
    {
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
        public void DoUpdateTextProperty(string parameterName, string s)
        {
            Debug.WriteLine($"DoSyncWorkParams: {s}");
            this.HTMLText = s;
        }



        [Obsolete("This was just a test to find out the different possibilities")]
        public async void EvaluateMethodParamsAndAsyncReturn(string command = "bold")
        {
            await this.InvokeJavaScriptAsync(
                 "EvaluateMethodParams",  // JavaScript method name
                 HybridSampleJSContext.Default.String, // JSON serialization info for return type
                 ["Test 1", "Test 2"], // Parameter values
                 [HybridSampleJSContext.Default.String, HybridSampleJSContext.Default.String]);

            // JSON serialization info for each parameter

            // string statusResult = string.Empty;

            bool? asyncResult = await this.InvokeJavaScriptAsync<bool>(
                "EvaluateMethodParamsAndAsyncReturn", // JavaScript method name
                HybridSampleJSContext.Default.Boolean, // JSON serialization info for return type
                ["new_key", "new_value"], // Parameter values
                [HybridSampleJSContext.Default.String, HybridSampleJSContext.Default.String]); // JSON serialization info for each parameter

            if (asyncResult is null)
            {
                Debug.WriteLine("Something went wrong");
                // statusResult += Environment.NewLine + $"Received no result for operation.";
            }
            else
            {
                Debug.WriteLine($"Received result from JavaScript method: {asyncResult}");
                // statusResult += Environment.NewLine + $"Received result from JavaScript method: {string.Join(",", asyncResult)}";
                // statusResult = asyncResult.ToString();
            }

            string? asyncNewText = await this.InvokeJavaScriptAsync<string>(
                "EvaluateMethodParamsAndReturnText", // JavaScript method name
                HybridSampleJSContext.Default.String, // JSON serialization info for return type
                ["bold", "undefined"], // Parameter values
                [HybridSampleJSContext.Default.String, HybridSampleJSContext.Default.String]); // JSON serialization info for each parameter

            if (asyncNewText is null)
            {
                Debug.WriteLine("Something went wrong");
                // statusResult += Environment.NewLine + $"Received no result for operation.";
            }
            else
            {
                Debug.WriteLine($"Received result from JavaScript method: {asyncNewText}");
                // statusResult += Environment.NewLine + $"Received result from JavaScript method: {string.Join(",", asyncResult)}";
                // statusResult = asyncResult.ToString();
            }
        }

        [Obsolete]
        public async void OnInvokeAsyncJSMethod()
        {
            string statusResult = string.Empty;

            Dictionary<string, string>? asyncResult = await this.InvokeJavaScriptAsync<Dictionary<string, string>>(
                "EvaluateMeWithParamsAndAsyncReturn", // JavaScript method name
                HybridSampleJSContext.Default.DictionaryStringString, // JSON serialization info for return type
                ["new_key", "new_value"], // Parameter values
                [HybridSampleJSContext.Default.String, HybridSampleJSContext.Default.String]); // JSON serialization info for each parameter

            if (asyncResult is null)
            {
                statusResult += Environment.NewLine + $"Received no result for operation.";
            }
            else
            {
                statusResult += Environment.NewLine + $"Received result from JavaScript method: {string.Join(",", asyncResult)}";
            }

            // Dispatcher.Dispatch(() => editor.Text += statusResult);
        }

    }
}
