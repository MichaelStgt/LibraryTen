using System.IO;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace LibaryTen.Maui.Generators
{
    [Generator]
    public class FontGenerator : IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            // 1. Find all "AdditionalFiles" that end in .ttf or .otf
            var fontFiles = context.AdditionalTextsProvider
                .Where(file => file.Path.EndsWith(".ttf") || file.Path.EndsWith(".otf"))
                .Select((text, token) => Path.GetFileName(text.Path));

            // 2. Collect them all into a list
            var fontProvider = fontFiles.Collect();

            // 3. Generate the source code
            context.RegisterSourceOutput(fontProvider, (spc, fonts) =>
            {
                if (fonts.IsDefaultOrEmpty) return;

                var sb = new StringBuilder();

                // Header
                sb.AppendLine("using Microsoft.Maui.Hosting;");
                sb.AppendLine("namespace LibraryTen.Maui.Generated"); // Change to your preferred namespace
                sb.AppendLine("{");

                // Static Class for XAML usage
                sb.AppendLine("    public static class FontDefinitions");
                sb.AppendLine("    {");

                foreach (var fontFile in fonts)
                {
                    // Logic: Input "MaterialSymbols-Bold.ttf" -> Property "MaterialSymbolsBold"
                    // Alias logic: usually filename is the safest alias unless you parse specific naming conventions
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fontFile);
                    string propertyName = SanitizeIdentifier(fileNameWithoutExt) + "FontFamily";

                    sb.AppendLine($"        public static string {propertyName} => \"{fileNameWithoutExt}\";");
                }

                sb.AppendLine("    }"); // End Class

                // Extension Method for MauiProgram.cs
                sb.AppendLine("    public static class FontDefintionExtension");
                sb.AppendLine("    {");
                sb.AppendLine("        public static MauiAppBuilder ConfigureAutoFonts(this MauiAppBuilder builder)");
                sb.AppendLine("        {");
                sb.AppendLine("            builder.ConfigureFonts(fonts =>");
                sb.AppendLine("            {");

                foreach (var fontFile in fonts)
                {
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fontFile);
                    string propertyName = SanitizeIdentifier(fileNameWithoutExt) + "FontFamily";

                    // We map the filename to the Alias (which matches the static property value)
                    sb.AppendLine($"                fonts.AddFont(\"{fontFile}\", FontDefinitions.{propertyName});");
                }

                sb.AppendLine("            });");
                sb.AppendLine("            return builder;");
                sb.AppendLine("        }");
                sb.AppendLine("    }"); // End Extension Class

                sb.AppendLine("}"); // End Namespace

                spc.AddSource("FontDefinitions.g.cs", sb.ToString());
            });
        }

        // Helper to ensure filenames are valid C# identifiers (removes spaces, dashes, etc)
        private static string SanitizeIdentifier(string input)
        {
            return new string(input.Where(c => char.IsLetterOrDigit(c)).ToArray());
        }
    }
}