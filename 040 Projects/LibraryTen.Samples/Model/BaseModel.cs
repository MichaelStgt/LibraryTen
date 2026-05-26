namespace LibraryTen.Samples.Model
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public partial class BaseModel : ObservableObject
    {
        [ObservableProperty]
        public partial string ID
        {
            get; set;
        }
    }
}
