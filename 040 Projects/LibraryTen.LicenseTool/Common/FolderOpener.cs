// <copyright file="FolderOpener.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously

namespace LibraryTen.LicenseTool.Common
{
    /// <summary>
    /// The folder opener.
    /// </summary>
    public static class FolderOpener
    {
        /// <summary>
        /// Open folder asynchronously.
        /// </summary>
        /// <param name="folderPath">The folder path.</param>
        /// <returns><![CDATA[Task<bool>]]></returns>
        public static async Task<bool> OpenFolderAsync(string folderPath)
        {
#if WINDOWS
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = folderPath,
                    UseShellExecute = true,
                    Verb = "open",
                };
                System.Diagnostics.Process.Start(psi);
                return true;
            }
            catch
            {
                return false;
            }

#elif MACCATALYST
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "open",
                Arguments = $"\"{folderPath}\"",
                UseShellExecute = false
            };
            System.Diagnostics.Process.Start(psi);
            return true;
        }
        catch
        {
            return false;
        }

#else
            // iOS + Android → No direct folder opening available
            await Shell.Current.DisplayAlert(
                "Not Supported",
                "Opening folders is not supported on this platform.",
                "OK");

            return false;
#endif
        }
    }
}

#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously

