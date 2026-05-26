// <copyright file="StorageExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System
{
    using System.Text;

    /// <summary>
    /// Defines the <see cref="StorageExtensions" />.
    /// </summary>
    [Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0059:Unnecessary assignment of a value", Justification = "<Pending>")]
    public static class StorageExtensions
    {
        #region Methods

        public static async Task<string> CopyFileAsync(string sourceFile, string targetPath, bool addTimestamp = false)
        {
            try
            {

                string fileName = Path.GetFileName(sourceFile);
                string destinationPath = Path.Combine(targetPath, fileName);

                // If file exists → append timestamp
                if (File.Exists(destinationPath))
                {
                    string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                    string ext = Path.GetExtension(fileName);
                    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    fileName = $"{nameWithoutExt}_{timestamp}{ext}";
                    destinationPath = Path.Combine(targetPath, fileName);
                }

#if IOS
                // On iOS, we need to start accessing the security-scoped resource
                try
                {
                    File.Copy(sourceFile, destinationPath);
                    return destinationPath;
                }
                catch
                {
                    throw new Exception();
                    //using var fs = File.OpenRead(sourceFile);
                    //var saveResult = await FileSaver.Default.SaveAsync(fileName, fs, CancellationToken.None);
                    //saveResult.EnsureSuccess();
                    //return fileName;
                }
#else
                // On Android / Windows just copy
                File.Copy(sourceFile, destinationPath, overwrite: false);
                return destinationPath;
#endif
            }
            catch // (Exception)
            {
                throw;
            }
        }


        //        /// <summary>
        //        /// Copy the file asynchronously.
        //        /// </summary>
        //        /// <param name="sourceFile">The source file.</param>
        //        /// <param name="folderPickerResult">The folder picker result.</param>
        //        /// <param name="addTimestamp">If true, add timestamp.</param>
        //        /// <returns><![CDATA[Task<string>]]>.</returns>
        //        public static async Task<string> CopyFileAsync(string sourceFile, FolderPickerResult? folderPickerResult = null, bool addTimestamp = false)
        //        {
        //            try
        //            {
        //                if (folderPickerResult == null)
        //                {
        //                    if (FolderPicker.Default is null)
        //                    {
        //                        throw new PlatformNotSupportedException("FolderPicker.Default is not supported on this platform.");
        //                    }

        //                    folderPickerResult = await FolderPicker.Default.PickAsync(CancellationToken.None);
        //                }

        //                if (!folderPickerResult.IsSuccessful || string.IsNullOrWhiteSpace(folderPickerResult.Folder?.Path))
        //                {
        //                    throw new InvalidOperationException("No folder selected.");
        //                }

        //                string fileName = Path.GetFileName(sourceFile);
        //                string destinationPath = Path.Combine(folderPickerResult.Folder.Path, fileName);

        //                // If file exists → append timestamp
        //                if (File.Exists(destinationPath))
        //                {
        //                    string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
        //                    string ext = Path.GetExtension(fileName);
        //                    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        //                    fileName = $"{nameWithoutExt}_{timestamp}{ext}";
        //                    destinationPath = Path.Combine(folderPickerResult.Folder.Path, fileName);
        //                }

        //#if IOS
        //                // On iOS, we need to start accessing the security-scoped resource
        //                try
        //                {
        //                    File.Copy(sourceFile, destinationPath);
        //                    return destinationPath;
        //                }
        //                catch
        //                {
        //                    using var fs = File.OpenRead(sourceFile);
        //                    var saveResult = await FileSaver.Default.SaveAsync(fileName, fs, CancellationToken.None);
        //                    saveResult.EnsureSuccess();
        //                    return fileName;
        //                }
        //#else
        //                // On Android / Windows just copy
        //                File.Copy(sourceFile, destinationPath, overwrite: false);
        //                return destinationPath;
        //#endif
        //            }
        //            catch // (Exception)
        //            {
        //                throw;
        //            }
        //        }

        ///// <summary>
        ///// Pick folder path asynchronously.
        ///// </summary>
        ///// <param name="cancellationToken">The cancellation token.</param>
        ///// <returns><![CDATA[Task<FolderPickerResult>]]>.</returns>
        //public static async Task<FolderPickerResult?> PickFolderAsync(CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        if (FolderPicker.Default is null)
        //        {
        //            throw new PlatformNotSupportedException("FolderPicker.Default is not supported on this platform.");
        //        }

        //        FolderPickerResult? folderResult = await FolderPicker.Default.PickAsync(cancellationToken).ConfigureAwait(false);

        //        if (!folderResult.IsSuccessful || folderResult.Folder == null || string.IsNullOrWhiteSpace(folderResult.Folder?.Path))
        //        {
        //            return null;
        //            // throw new InvalidOperationException("No folder selected.");
        //        }

        //        // Store path before releasing references
        //        FolderPickerResult? result = folderResult;

        //        // Explicitly release references to prevent Windows Explorer blocking
        //        folderResult = default;

        //        return result;
        //    }
        //    finally
        //    {
        //        // Let the Garbage Collector collect all dependencies and wait to clean up
        //        GC.Collect();
        //        GC.WaitForPendingFinalizers();
        //    }
        //}

        ///// <summary>
        ///// Pick folder path asynchronously.
        ///// </summary>
        ///// <param name="initialPath">The initial path.</param>
        ///// <param name="cancellationToken">The cancellation token.</param>
        ///// <returns><![CDATA[Task<FolderPickerResult?>]]>.</returns>
        //public static async Task<FolderPickerResult?> PickFolderAsync(string initialPath, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        if (FolderPicker.Default is null)
        //        {
        //            throw new PlatformNotSupportedException("FolderPicker.Default is not supported on this platform.");
        //        }

        //        FolderPickerResult? folderResult = await FolderPicker.Default.PickAsync(initialPath, cancellationToken);

        //        if (!folderResult.IsSuccessful || folderResult.Folder == null)
        //        {
        //            throw new InvalidOperationException("No folder selected.");
        //        }

        //        // Store path before releasing references
        //        FolderPickerResult? result = folderResult;

        //        // Explicitly release references to prevent Windows Explorer blocking
        //        folderResult = default;

        //        return result;
        //    }
        //    finally
        //    {
        //        // Let the Garbage Collector collect all dependencies and wait to clean up
        //        GC.Collect();
        //        GC.WaitForPendingFinalizers();
        //    }
        //}

        ///// <summary>
        ///// Pick folder path asynchronously.
        ///// </summary>
        ///// <param name="cancellationToken">The cancellation token.</param>
        ///// <returns><![CDATA[Task<string?>]]>.</returns>
        //public static async Task<string?> PickFolderPathAsync(CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        if (FolderPicker.Default is null)
        //        {
        //            throw new PlatformNotSupportedException("FolderPicker.Default is not supported on this platform.");
        //        }

        //        FolderPickerResult? folderResult = await FolderPicker.Default.PickAsync(cancellationToken);

        //        if (!folderResult.IsSuccessful || folderResult.Folder == null || string.IsNullOrWhiteSpace(folderResult.Folder?.Path))
        //        {
        //            // return null;
        //            throw new InvalidOperationException("No folder selected.");
        //        }

        //        // Store path before releasing references
        //        var path = folderResult.Folder.Path;

        //        // Explicitly release references to prevent Windows Explorer blocking
        //        folderResult = default;

        //        return path;
        //    }
        //    finally
        //    {
        //        // Let the Garbage Collector collect all dependencies and wait to clean up
        //        GC.Collect();
        //        GC.WaitForPendingFinalizers();
        //    }
        //}

        ///// <summary>
        ///// Pick folder path asynchronously.
        ///// </summary>
        ///// <param name="initialPath">The initial path.</param>
        ///// <param name="cancellationToken">The cancellation token.</param>
        ///// <returns><![CDATA[Task<string>]]>.</returns>
        //public static async Task<string> PickFolderPathAsync(string initialPath, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        if (FolderPicker.Default is null)
        //        {
        //            throw new PlatformNotSupportedException("FolderPicker.Default is not supported on this platform.");
        //        }

        //        FolderPickerResult? folderResult = await FolderPicker.Default.PickAsync(initialPath, cancellationToken);

        //        if (!folderResult.IsSuccessful || folderResult.Folder == null)
        //        {
        //            throw new InvalidOperationException("No folder selected.");
        //        }

        //        // Store path before releasing references
        //        var path = folderResult.Folder.Path;

        //        // Explicitly release references to prevent Windows Explorer blocking
        //        folderResult = default;

        //        return path;
        //    }
        //    finally
        //    {
        //        // Let the Garbage Collector collect all dependencies and wait to clean up
        //        GC.Collect();
        //        GC.WaitForPendingFinalizers();
        //    }
        //}

        /// <summary>
        /// The SaveFile.
        /// </summary>
        /// <param name="stream">The stream<see cref="Stream"/>.</param>
        /// <param name="fileName">The fileName<see cref="string"/>.</param>
        /// <param name="folderPath">The folderPath<see cref="string"/>.</param>
        /// <returns>The <see cref="Task{bool}"/>.</returns>
        public static Task<bool> SaveFile(Stream stream, string? fileName = default, string? folderPath = default)
        {
            if (fileName == default)
            {
                string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss").Replace(":", "-");

                fileName = $"StorageExtensions ({dateTime}).txt";
            }

            if (folderPath == default)
            {
                folderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }

            string fullFilePath = Path.Combine(folderPath, fileName);

            using (FileStream filestream = new FileStream(fullFilePath, FileMode.Create))
            {
                stream.CopyTo(filestream);
            }

            return Task.FromResult(true);
        }

        /// <summary>
        /// The SaveFile.
        /// </summary>
        /// <param name="s">The s<see cref="string"/>.</param>
        /// <param name="fileName">The fileName<see cref="string"/>.</param>
        /// <param name="folderPath">The folderPath<see cref="string"/>.</param>
        /// <returns>The <see cref="Task{bool}"/>.</returns>
        public static async Task<bool> SaveFile(string s, string? fileName = default, string? folderPath = default)
        {
            if (fileName == default)
            {
                string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss").Replace(":", "-");

                fileName = $"StorageExtensions ({dateTime}).txt";
            }

            if (folderPath == default)
            {
                folderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }

            string fullFilePath = Path.Combine(folderPath, fileName);

            using (FileStream fileStream = new FileStream(fullFilePath, FileMode.Create))
            {
                var data = Encoding.UTF8.GetBytes(s);
                await fileStream.WriteAsync(data, 0, data.Length);
                fileStream.Close();
            }

            return true;
        }

        #endregion
    }
}
