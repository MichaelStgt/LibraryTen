using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace LibraryTen.Maui.Generators
{
    [Generator]
    public class FontGenerator : IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            // 1. Get the Font Files
            var fontFiles = context.AdditionalTextsProvider
                .Where(file => file.Path.EndsWith(".ttf") || file.Path.EndsWith(".otf"));

            // 2. Get the Compilation Options (to read .csproj properties)
            var compilationAndFiles = fontFiles.Collect().Combine(context.AnalyzerConfigOptionsProvider);

            // 3. Generate Source
            context.RegisterSourceOutput(compilationAndFiles, (spc, source) =>
            {
                var (files, optionsProvider) = source;
                var globalOptions = optionsProvider.GlobalOptions;

                // --- READ CONFIGURATION ---

                // A. Get Root Namespace
                // We try to read the "RootNamespace" property. If it's missing, we fall back to "MauiApp".
                if (!globalOptions.TryGetValue("build_property.RootNamespace", out var rootNamespace) || string.IsNullOrWhiteSpace(rootNamespace))
                {
                    rootNamespace = "MauiApp";
                }

                // B. Get Optional Namespace Suffix (e.g., "Resources")
                globalOptions.TryGetValue("build_property.FontGenSuffix", out var nsSuffix);

                // C. Get Filter (e.g., "Bold;Regular")
                globalOptions.TryGetValue("build_property.FontGenFilter", out var filterRaw);
                string[] filters = string.IsNullOrWhiteSpace(filterRaw)
                    ? Array.Empty<string>()
                    : filterRaw.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);


                // --- BUILD NAMESPACE ---

                var fullNamespace = rootNamespace;
                if (!string.IsNullOrWhiteSpace(nsSuffix))
                {
                    fullNamespace += $".{nsSuffix}";
                }
                fullNamespace += ".Generated";


                // --- GENERATE CODE ---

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

                    // --- FILTER LOGIC ---
                    // If filters exist, skip file if it doesn't contain ANY of the filter words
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
                        if (!match) continue; // Skip this file
                    }

                    validFiles.Add(file.Path); // Keep full path for registration

                    string propertyName = SanitizeIdentifier(fileNameWithoutExt) + "FontFamily";
                    sb.AppendLine($"        public static string {propertyName} => \"{fileNameWithoutExt}\";");
                }

                sb.AppendLine("    }"); // End Class FontDefinitions

                // Extension Method
                sb.AppendLine("    public static class FontAppExtensions");
                sb.AppendLine("    {");
                sb.AppendLine("        public static MauiAppBuilder ConfigureAutoFonts(this MauiAppBuilder builder)");
                sb.AppendLine("        {");
                sb.AppendLine("            builder.ConfigureFonts(fonts =>");
                sb.AppendLine("            {");

                foreach (var filePath in validFiles)
                {
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
                    string propertyName = SanitizeIdentifier(fileNameWithoutExt) + "FontFamily";
                    // Note: We use the Filename as the Alias here to keep it simple and robust
                    sb.AppendLine($"                fonts.AddFont(\"{Path.GetFileName(filePath)}\", FontDefinitions.{propertyName});");
                }

                sb.AppendLine("            });");
                sb.AppendLine("            return builder;");
                sb.AppendLine("        }");
                sb.AppendLine("    }");

                sb.AppendLine("}"); // End Namespace

                spc.AddSource("FontDefinitions.g.cs", sb.ToString());
            });
        }

        private static string SanitizeIdentifier(string input)
        {
            return new string(input.Where(c => char.IsLetterOrDigit(c)).ToArray());
        }
    }
}