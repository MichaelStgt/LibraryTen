

namespace LibraryTen.Samples.View;

using LibraryTen.Samples.ViewModel;

public partial class ProductsPage : ContentPage
{
    public ProductsViewModel ViewModel
    {
        get;
        set;
    }

    public ProductsPage(ProductsViewModel viewModel)
    {
        this.InitializeComponent();
        this.ViewModel = viewModel;
        this.BindingContext = this.ViewModel;
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
        if (this.BindingContext is ProductsViewModel pvd)
        {
            //if (pvd.Products.Count == 0)
            //{
            await pvd.LoadProductsAsync();
            // }
        }

    }
}

