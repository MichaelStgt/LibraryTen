namespace LibraryTen.Samples.ViewModel
{
    using MVVMBaseTen.Common;

    public class CurrencyModelDetailViewModel : MVVMBase.ViewModel.BaseDetailViewModel<CurrencyModel>, ISingletonDependency
    {
        public CurrencyModelDetailViewModel(MVVMBase.Abstractions.ICloudService? cloudService)
            : base(cloudService)
        {
            this.Title = "Currency Detail";
        }
    }
}
