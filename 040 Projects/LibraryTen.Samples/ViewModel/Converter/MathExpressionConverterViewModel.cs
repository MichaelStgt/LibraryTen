using CommunityToolkit.Mvvm.ComponentModel;

namespace LibraryTen.Samples.ViewModel
{
    public partial class MathExpressionConverterViewModel : ObservableViewModel
    {
        [ObservableProperty]
        public partial double SliderValue { get; set; } = 50;
    }
}