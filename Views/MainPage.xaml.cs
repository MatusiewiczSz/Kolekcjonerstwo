using CollectionManager.Models;
using CollectionManager.ViewModels;
using CollectionManager.Services;

namespace CollectionManager.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainViewModel(new FileDataService());
        }

        private async void OnCollectionTapped(object sender, TappedEventArgs e)
        {
            if (sender is SwipeView swipeView && swipeView.BindingContext is CollectionModel selected)
            {
                if (Shell.Current != null)
                {
                    await Shell.Current.Navigation.PushAsync(new CollectionDetailPage(selected));
                }
            }
        }
    }
}