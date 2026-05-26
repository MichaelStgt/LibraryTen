using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions; // Added for strip logic
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace LibraryTen.Maui.Generators
{
    [Generator]
    public class FontGenerator : IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            var fontFiles = context.AdditionalTextsProvider
                .Where(file => file.Path.EndsWith(".ttf") || file.Path.EndsWith(".otf"));

            var compilationAndFiles = fontFiles.Collect().Combine(context.AnalyzerConfigOptionsProvider);

            context.RegisterSourceOutput(compilationAndFiles, (spc, source) =>
            {
                var (files, optionsProvider) = source;
                var globalOptions = optionsProvider.GlobalOptions;

                // --- 1. READ CONFIGURATION ---

                // Root Namespace
                if (!globalOptions.TryGetValue("build_property.RootNamespace", out var rootNamespace) || string.IsNullOrWhiteSpace(rootNamespace))
                {
                    rootNamespace = "MauiApp";
                }

                // Suffix (e.g. "Resources")
                globalOptions.TryGetValue("build_property.FontGenSuffix", out var nsSuffix);

                // Filter (e.g. "Bold")
                globalOptions.TryGetValue("build_property.FontGenFilter", out var filterRaw);
                string[] filters = string.IsNullOrWhiteSpace(filterRaw)
                    ? Array.Empty<string>()
                    : filterRaw.Split(new[] { ',', '|', ';' }, StringSplitOptions.RemoveEmptyEntries);

                // Strip Words (e.g. "Regular;Medium") - NEW
                globalOptions.TryGetValue("build_property.FontGenStripWords", out var stripRaw);
                string[] stripWords = string.IsNullOrWhiteSpace(stripRaw)
                    ? Array.Empty<string>()
                    : stripRaw.Split(new[] { ',', '|', ';' }, StringSplitOptions.RemoveEmptyEntries);


                // --- 2. BUILD NAMESPACE ---

                var fullNamespace = rootNamespace;
                if (!string.IsNullOrWhiteSpace(nsSuffix))
                {
                    fullNamespace += $".{nsSuffix}";
                }
                fullNamespace += ".Generated";


                // --- 3. GENERATE CODE ---

                if (files.IsDefaultOrEmpty) return;

                var sb = new StringBuilder();
                sb.AppendLine("using Microsoft.Maui.Hosting;");
                sb.AppendLine($"namespace {fullNamespace}");
                sb.AppendLine("{");

                sb.AppendLine("    public static class FontDefinitions");
                sb.AppendLine("    {");

                var validFiles = new System.Collections.Generic.List<string>();

                foreach (var file in files)
                {
                    string fileName = Path.GetFileName(file.Path);
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(file.Path);

                    // A. FILTER LOGIC
                    if (filters.Length > 0)
                    {
                        bool match = false;
                        foreach (var f in filters)
                        {
                            if (fileNameWithoutExt.IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                match = true;
                                break;
                            }
                        }
                        if (!match) continue;
                    }

                    validFiles.Add(file.Path);

                    // B. STRIP LOGIC (NEW)
                    // We modify the name used for the static property, but NOT the filename used for registration
                    string propertyNameRaw = fileNameWithoutExt;

                    foreach (var word in stripWords)
                    {
                        // Remove word, case-insensitive
                        propertyNameRaw = Regex.Replace(propertyNameRaw, Regex.Escape(word), "", RegexOptions.IgnoreCase);
                    }

                    // Clean up any double dashes or leftover mess from stripping
                    string propertyName = SanitizeIdentifier(propertyNameRaw) + "FontFamily";

                    // Fallback: If stripping removed everything (e.g. file is "Regular.ttf" and we stripped "Regular")
                    if (string.IsNullOrWhiteSpace(SanitizeIdentifier(propertyNameRaw)))
                    {
                        propertyName = SanitizeIdentifier(fileNameWithoutExt) + "FontFamily";
                    }

                    sb.AppendLine($"        public static string {propertyName} => \"{fileNameWithoutExt}\";");
                }

                sb.AppendLine("    }");

                sb.AppendLine("    public static class FontAppExtensions");
                sb.AppendLine("    {");
                sb.AppendLine("        public static MauiAppBuilder ConfigureAutoFonts(this MauiAppBuilder builder)");
                sb.AppendLine("        {");
                sb.AppendLine("            builder.ConfigureFonts(fonts =>");
                sb.AppendLine("            {");

                foreach (var filePath in validFiles)
                {
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);

                    // We recreate the property name here to ensure the Extension maps correctly to the Static Class
                    string propertyNameRaw = fileNameWithoutExt;
                    foreach (var word in stripWords)
                    {
                        propertyNameRaw = Regex.Replace(propertyNameRaw, Regex.Escape(word), "", RegexOptions.IgnoreCase);
                    }
                    string propertyName = SanitizeIdentifier(propertyNameRaw) + "FontFamily";
                    if (string.IsNullOrWhiteSpace(SanitizeIdentifier(propertyNameRaw))) propertyName = SanitizeIdentifier(fileNameWithoutExt) + "FontFamily";

                    // The ALIAS matches the static property value (the original filename)
                    sb.AppendLine($"                fonts.AddFont(\"{Path.GetFileName(filePath)}\", FontDefinitions.{propertyName});");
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
            // Simple sanitizer: allows letters/digits, skips everything else
            return new string(input.Where(c => char.IsLetterOrDigit(c)).ToArray());
        }
    }
}