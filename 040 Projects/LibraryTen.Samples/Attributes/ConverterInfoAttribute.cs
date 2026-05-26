using System;

namespace LibraryTen.Samples.Attributes // Adjust namespace as needed
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true)]
    public class SampleInfoAttribute : Attribute
    {
        public string DisplayName
        {
            get;
        }
        public string Description
        {
            get;
        }

        // You could add more properties here later, like 'IconGlyph' or 'Category'

        public SampleInfoAttribute(string displayName, string description)
        {
            this.DisplayName = displayName;
            this.Description = description;
        }
    }
}