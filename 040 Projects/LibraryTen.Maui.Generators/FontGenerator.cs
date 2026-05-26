using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
// UNCOMMENT THIS TO DEBUG:
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
// using Microsoft.CodeAnalysis.Diagnostics;
// using static System.Net.WebRequestMethods;

namespace LibraryTen.Maui.Generators
{
    [Generator]
    public class FontGenerator : IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            // Inside Initialize...
            // var logPath = @"C:\Temp\MauiGenLog.txt"; // Make sure this folder exists

            // DEBUGGING TIP: Uncomment the next line to launch the debugger when the build starts
            // Debugger.Launch();

            IncrementalValuesProvider<AdditionalText> fontFiles = context.AdditionalTextsProvider
                .Where(file => file.Path.EndsWith(".ttf") || file.Path.EndsWith(".otf"));

            var compilationAndFiles = fontFiles.Collect().Combine(context.AnalyzerConfigOptionsProvider);

            context.RegisterSourceOutput(compilationAndFiles, (spc, source) =>
            {
                var (files, optionsProvider) = source;
                var globalOptions = optionsProvider.GlobalOptions;

                // --- 1. READ CONFIGURATION ---

                if (!globalOptions.TryGetValue("build_property.RootNamespace", out var rootNamespace) || string.IsNullOrWhiteSpace(rootNamespace))
                {
                    rootNamespace = "MauiApp";
                }

                Debug.WriteLine($"warning LTMG0001:[FontGenerator] Root Namespace: {rootNamespace}");

                globalOptions.TryGetValue("build_property.FontGenSuffix", out var nsSuffix);
                globalOptions.TryGetValue("build_property.FontGenFilter", out var filterRaw);
                globalOptions.TryGetValue("build_property.FontGenStripWords", out var stripRaw);

                // NEW: Read the Default Font Name
                globalOptions.TryGetValue("build_property.FontDefaultName", out var defaultFontName);

                string[] filters = string.IsNullOrWhiteSpace(filterRaw)
                    ? Array.Empty<string>()
                    : filterRaw.Split(new[] { ',', '|', ';' }, StringSplitOptions.RemoveEmptyEntries);

                string[] stripWords = string.IsNullOrWhiteSpace(stripRaw)
                    ? Array.Empty<string>()
                    : stripRaw.Split(new[] { ',', '|', ';' }, StringSplitOptions.RemoveEmptyEntries);

                // --- 2. PRE-PROCESS DATA ---
                // We process the logic ONCE here to ensure Class and Extension match perfectly.

                List<(string FileName, string PropertyName, string FilePath)> processedFonts = new List<(string FileName, string PropertyName, string FilePath)>();

                foreach (var file in files)
                {
                    string fileName = Path.GetFileName(file.Path);
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(file.Path);

                    // A. FILTER
                    if (filters.Length > 0)
                    {
                        bool match = false;
                        foreach (var f in filters)
                        {
                            if (fileNameWithoutExt.IndexOf(f.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                match = true;
                                break;
                            }
                        }
                        if (!match)
                        {
                            continue;
                        }
                    }

                    // B. STRIP
                    string tempName = fileNameWithoutExt;
                    foreach (var word in stripWords)
                    {
                        tempName = Regex.Replace(tempName, Regex.Escape(word.Trim()), "", RegexOptions.IgnoreCase);
                    }

                    // C. REPLACE DEFAULT (NEW)
                    // If we defined a default name (e.g. "Roboto") and the current file starts with it
                    if (!string.IsNullOrWhiteSpace(defaultFontName) &&
                        tempName.StartsWith(defaultFontName, StringComparison.OrdinalIgnoreCase))
                    {
                        // Replace "Roboto" with "Default" at the start of the string
                        // Regex here ensures we only replace the start
                        var regex = new Regex("^" + Regex.Escape(defaultFontName), RegexOptions.IgnoreCase);
                        tempName = regex.Replace(tempName, "Default");
                    }

                    // D. SANITIZE
                    string finalPropertyName = SanitizeIdentifier(tempName);

                    // Safety check if we stripped everything away
                    if (string.IsNullOrWhiteSpace(finalPropertyName))
                    {
                        finalPropertyName = SanitizeIdentifier(fileNameWithoutExt);
                    }

                    finalPropertyName += "FontFamily";

                    processedFonts.Add((fileNameWithoutExt, finalPropertyName, file.Path));
                }


                // --- 3. GENERATE CODE ---

                if (processedFonts.Count == 0)
                {
                    return;
                }

                // behr, michael
                var fullNamespace = rootNamespace;

                if (!string.IsNullOrWhiteSpace(nsSuffix))
                {
                    fullNamespace += $".{nsSuffix}";
                }

                fullNamespace += ".Generated";

                var sb = new StringBuilder();
                sb.AppendLine("// <auto-generated />");
                sb.AppendLine("using Microsoft.Maui.Hosting;");
                sb.AppendLine($"namespace {fullNamespace}");
                sb.AppendLine("{");

                // Static Class
                sb.AppendLine("    public static class FontDefinitions");
                sb.AppendLine("    {");
                //foreach (var font in processedFonts)
                foreach ((string FileName, string PropertyName, string FilePath) font
                    in processedFonts.OrderBy(ob => ob.PropertyName))
                {
                    // Property Name = Default...
                    // Value = "Roboto-Bold" (Original Filename)
                    sb.AppendLine($"        public static string {font.PropertyName} => \"{font.FileName}\";");
                }
                sb.AppendLine("    }");

                // Extension Method
                sb.AppendLine("    public static class FontAppExtensions");
                sb.AppendLine("    {");
                sb.AppendLine("        public static MauiAppBuilder ConfigureAutoFonts(this MauiAppBuilder builder)");
                sb.AppendLine("        {");
                sb.AppendLine("            builder.ConfigureFonts(fonts =>");
                sb.AppendLine("            {");
                foreach ((string FileName, string PropertyName, string FilePath) font
                    in processedFonts.OrderBy(ob => ob.PropertyName))
                {
                    // Alias logic matches the static property value
                    sb.AppendLine($"                fonts.AddFont(\"{Path.GetFileName(font.FilePath)}\", FontDefinitions.{font.PropertyName});");
                }
                sb.AppendLine("            });");
                sb.AppendLine("            return builder;");
                sb.AppendLine("        }");
                sb.AppendLine("    }");

                sb.AppendLine("}");

                spc.AddSource("FontDefinitions.g.cs", sb.ToString());

            });
        }

        private static string SanitizeIdentifier(string input)
        {
            return new string(input.Where(c => char.IsLetterOrDigit(c)).ToArray());
        }
    }
}