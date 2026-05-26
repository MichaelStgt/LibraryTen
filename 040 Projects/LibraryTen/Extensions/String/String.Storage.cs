// <copyright file="String.Storage.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System
{
    using System.Threading.Tasks;

    /// <summary>
    /// Defines the <see cref="StringExtensions" />.
    /// </summary>
    public static partial class StringExtensions
    {
        #region Methods

        ///// <summary>
        ///// The PickAndSave.
        ///// </summary>
        ///// <param name="input">The input<see cref="string"/>.</param>
        ///// <param name="fileName">The fileName<see cref="string"/>.</param>
        ///// <param name="extension">The extension<see cref="string"/>.</param>
        ///// <param name="saverProgress">The saverProgress<see cref="Progress{double}"/>.</param>
        ///// <param name="cancellationToken">The cancellationToken<see cref="CancellationToken"/>.</param>
        ///// <returns>The <see cref="Task{FileSaverResult}"/>.</returns>
        //public static async Task<FileSaverResult> PickAndSave(this string input, string? fileName = null, string? extension = null, Progress<double>? saverProgress = null, CancellationToken cancellationToken = default)
        //{
        //    fileName ??= string.Concat("Temp ", DateTime.Now.ToString());

        //    extension ??= ".txt";

        //    if (!extension.Contains('.'))
        //    {
        //        extension = "." + extension;
        //    }

        //    if (cancellationToken == default)
        //    {
        //        cancellationToken = CancellationToken.None;
        //    }

        //    using var stream = new MemoryStream(Encoding.Default.GetBytes(input));

        //    if (saverProgress == default(Progress<double>))
        //    {
        //        double progress;
        //        saverProgress = new System.Progress<double>(percentage => progress = percentage);
        //    }

        //    // FileSaverResult fileSaverResult = await FileSaver.Default.SaveAsync(/*"c:\\temp\\",*/ outputFileName, stream, saverProgress, cancellationToken);
        //    FileSaverResult fileSaverResult = await FileSaver.Default.SaveAsync(fileName + extension, stream, saverProgress, CancellationToken.None);
        //    // FileSaverResult fileSaverResult = await FileSaver.Default.SaveAsync("c:\\temp\\", "test.txt", stream, saverProgress, CancellationToken.None);

        //    if (fileSaverResult.IsSuccessful)
        //    {
        //        await CMT.Maui.Alerts.Toast.Make($"The file was saved successfully to location: {fileSaverResult.FilePath}").Show(CancellationToken.None);
        //    }
        //    else
        //    {
        //        await CMT.Maui.Alerts.Toast.Make($"The file was not saved successfully with error: {fileSaverResult.Exception.Message}").Show(CancellationToken.None);
        //    }

        //    return fileSaverResult;
        //}

        /// <summary>
        /// The PickFile.
        /// </summary>
        /// <param name="options">The options<see cref="PickOptions"/>.</param>
        /// <returns>The <see cref="Task{FileResult}"/>.</returns>
        public static async Task<FileResult?> PickFile(PickOptions? options = default)
        {
            FileResult? fileResult = await FilePicker.PickAsync(options);

            if (fileResult != null)
            {
                return fileResult;
            }

            return null;
        }
        #endregion
    }
}