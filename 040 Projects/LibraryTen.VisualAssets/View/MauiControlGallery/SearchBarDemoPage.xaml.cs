using System.Reflection;

namespace LibraryTen.VisualAssets.View
{
    public partial class SearchBarDemoPage : ContentPage
    {
        public SearchBarDemoPage()
        {
            this.InitializeComponent();
        }

        void OnSearchBarButtonPressed(object sender, EventArgs args)
        {
            // Get the search text.
            SearchBar searchBar = (SearchBar)sender;
            string searchText = searchBar.Text;

            // Create a List and initialize the results Label.
            var list = new List<Tuple<Type, Type>>();
            ResultsLabel.Text = "";

            // Get assembly.
            Assembly assembly = typeof(Microsoft.Maui.Controls.View).GetTypeInfo().Assembly;

            // Loop through all the types.
            foreach (Type type in assembly.ExportedTypes)
            {
                TypeInfo typeInfo = type.GetTypeInfo();

                // Public types only.
                if (typeInfo.IsPublic)
                {
                    // Loop through the properties.
                    foreach (PropertyInfo property in typeInfo.DeclaredProperties)
                    {
                        // Check for a match
                        if (property.Name.Equals(searchText))
                        {
                            // Add it to the list.
                            list.Add(Tuple.Create<Type, Type>(type, property.PropertyType));
                        }
                    }
                }
            }

            if (list.Count == 0)
            {
                ResultsLabel.Text =
                    String.Format("No .NET MAUI properties with " +
                                  "the name of {0} were found",
                                  searchText);
            }
            else
            {
                foreach (Tuple<Type, Type> tuple in list)
                {
                    ResultsLabel.Text +=
                        String.Format("{0} type defines a property named {1} of type {2}",
                            tuple.Item1.Name, searchText, tuple.Item2.Name);
                    if (tuple != list.Last())
                    {
                        // resultsLabel.Text += "; and the ";
                        ResultsLabel.Text += Environment.NewLine;
                    }
                }

                ResultsLabel.Text += ".";
            }
        }
    }
}