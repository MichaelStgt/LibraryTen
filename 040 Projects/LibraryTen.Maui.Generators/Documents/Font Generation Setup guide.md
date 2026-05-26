Auto-Generated Font Management Setup GuideThis project uses a custom Roslyn Source Generator to automatically handle Font Registration and create type-safe accessors (x:Static).This eliminates the need for "Magic Strings" when referencing fonts in XAML or C#.How It WorksYou drop a .ttf or .otf file into Resources\Fonts.The Generator sees the file via the LibraryTen.Maui.Generators.targets bridge.It creates a static class FontDefinitions with properties like: FontDefinitions.DefaultBoldFontFamily.It creates an extension method ConfigureAutoFonts() that registers them in MauiProgram.cs.Setup Instructions (For New Projects or Refactoring)Step 1: Reference the GeneratorAdd the project reference to the Generator project. Crucially, set OutputItemType="Analyzer" and ReferenceOutputAssembly="false" so it runs during the build but isn't included as a runtime DLL.<ItemGroup>
    <ProjectReference Include="..\..\..\LibraryTen\040 Projects\LibraryTen.Maui.Generators\LibraryTen.Maui.Generators.csproj"
                      OutputItemType="Analyzer"
                      ReferenceOutputAssembly="false"/>
</ItemGroup>
Step 2: Include Fonts as MauiFontsUse wildcards to include your fonts.Important: Visual Studio often tries to add specific <MauiFont Include="X.ttf" /> entries when you drag-and-drop. Remove those specific entries and rely on the wildcard to keep the project file clean.<ItemGroup>
    <MauiFont Include="Resources\Fonts\*" />
    <MauiFont Include="Resources\Fonts\MaterialSymbols\*" />
</ItemGroup>
Step 3: Import the Bridge TargetsThis line is the "magic" that connects Step 2 to the Generator. It tells the compiler: "Take all MauiFonts and show them to the Generator." Without this, the generator sees nothing.<Import Project="..\..\..\LibraryTen\040 Projects\LibraryTen.Maui.Generators\build\LibraryTen.Maui.Generators.targets" />
Step 4: Configure Generation BehaviorCustomize how the C# properties are named via MSBuild properties.<PropertyGroup>
    <!-- Replaces "Roboto" with "Default" in the property name -->
    <FontDefaultName>Roboto</FontDefaultName>

    <!-- Adds a suffix to the namespace: YourApp.Resources.Generated -->
    <FontGenSuffix>Resources</FontGenSuffix>

    <!-- Only generate code for files containing these words -->
    <FontGenFilter>Bold,Regular,Medium,Thin,Icons</FontGenFilter>

    <!-- Removes these words from the property name for cleaner code -->
    <!-- Example: "Roboto-Regular" becomes "Roboto" (removed "Regular" and "-") -->
    <FontGenStripWords>Regular,-</FontGenStripWords>
</PropertyGroup>
Step 5: Expose Properties to CompilerYou must explicitly tell MSBuild to pass the variables from Step 4 to the Roslyn Generator.<ItemGroup>
    <CompilerVisibleProperty Include="FontDefaultName" />
    <CompilerVisibleProperty Include="RootNamespace" />
    <CompilerVisibleProperty Include="FontGenSuffix" />
    <CompilerVisibleProperty Include="FontGenFilter" />
    <CompilerVisibleProperty Include="FontGenStripWords" />
</ItemGroup>
Step 6: Cleanup (Critical)Visual Studio might try to add <AdditionalFiles> entries when you change build actions via the UI.Ensure there are NO explicit <AdditionalFiles> entries pointing to fonts in the .csproj file. The <Import> in Step 3 handles this automatically. If you see them, delete them.Usage in Code1. In MauiProgram.csbuilder.ConfigureAutoFonts();
2. In XAMLxmlns:res="clr-namespace:Syncfusion.Maui.ControlsGallery.Resources.Generated"
...
FontFamily="{x:Static res:FontDefinitions.DefaultBoldFontFamily}"
TroubleshootingCode not generating:Close Visual Studio, delete /bin and /obj folders, rebuild the Generator project, then rebuild this project.Properties missing:Check the <FontGenFilter> in Step 4 to ensure your font filenames match the filter.