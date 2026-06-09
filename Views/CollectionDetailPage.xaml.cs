using CollectionManager.Models;
using CollectionManager.ViewModels;

namespace CollectionManager.Views
{
    public partial class CollectionDetailPage : ContentPage
    {
        public CollectionDetailPage(CollectionModel collection)
        {
            InitializeComponent();
            BindingContext = new CollectionDetailViewModel(new Services.FileDataService(), collection);
        }

    }
}