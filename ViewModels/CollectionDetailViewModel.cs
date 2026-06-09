using CollectionManager.Models;
using CollectionManager.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace CollectionManager.ViewModels
{
    public class CollectionDetailViewModel : BaseViewModel
    {
        private readonly FileDataService _fileService;
        private readonly string _collectionId;

        public ObservableCollection<ItemModel> Items { get; set; }
        public ICommand AddItemCommand { get; }
        public ICommand DeleteItemCommand { get; }
        public ICommand EditItemCommand { get; }

        public CollectionDetailViewModel(FileDataService service, CollectionModel collection)
        {
            _fileService = service;
            _collectionId = collection.Id;
            Title = collection.Name;
            Items = new ObservableCollection<ItemModel>(_fileService.LoadItems(_collectionId));

            AddItemCommand = new Command(async () => await AddItem());
            DeleteItemCommand = new Command<ItemModel>(DeleteItem);
            EditItemCommand = new Command<ItemModel>(async (item) => await EditItem(item));
        }

        private string _title;
        public string Title { get => _title; set { _title = value; OnPropertyChanged(); } }

        private async Task AddItem()
        {
            if (App.Current?.MainPage == null) return;

            string name = await App.Current.MainPage.DisplayPromptAsync("Nowy Element", "Nazwa przedmiotu:", "OK", "Anuluj");
            if (string.IsNullOrWhiteSpace(name)) return;

            string price = await App.Current.MainPage.DisplayPromptAsync("Cena", "Podaj cenę (np. 150 zł):", "OK", "Anuluj");
            if (price == null) return;

            string status = await App.Current.MainPage.DisplayActionSheet("Wybierz status przedmiotu:", "Anuluj", null,
                "nowy", "lekko używany", "używany", "w opłakanym stanie");
            if (status == "Anuluj" || string.IsNullOrEmpty(status)) status = "nowy";

            string desc = await App.Current.MainPage.DisplayPromptAsync("Opis", "Dodaj szczegóły / opis przedmiotu:", "OK", "Anuluj");
            if (desc == null) return;

            Items.Add(new ItemModel { Name = name, Details = desc, Price = price, Status = status });
            _fileService.SaveItems(_collectionId, new List<ItemModel>(Items));
        }

        private async Task EditItem(ItemModel item)
        {
            if (item == null || App.Current?.MainPage == null) return;

            string newName = await App.Current.MainPage.DisplayPromptAsync("Edycja", "Zmień nazwę przedmiotu:", "OK", "Anuluj", initialValue: item.Name);
            if (newName == null) return;
            if (string.IsNullOrWhiteSpace(newName)) newName = item.Name;

            string newPrice = await App.Current.MainPage.DisplayPromptAsync("Edycja", "Zmień cenę:", "OK", "Anuluj", initialValue: item.Price);
            if (newPrice == null) return;

            string newStatus = await App.Current.MainPage.DisplayActionSheet("Zmień status przedmiotu:", "Anuluj", null,
                "nowy", "lekko używany", "używany", "w opłakanym stanie");
            if (newStatus == "Anuluj" || string.IsNullOrEmpty(newStatus)) newStatus = item.Status;

            string newDesc = await App.Current.MainPage.DisplayPromptAsync("Edycja", "Zmień opis przedmiotu:", "OK", "Anuluj", initialValue: item.Details);
            if (newDesc == null) return;

            int index = Items.IndexOf(item);
            if (index >= 0)
            {
                Items[index] = new ItemModel
                {
                    Name = newName,
                    Details = newDesc,
                    Price = newPrice,
                    Status = newStatus
                };
            }

            _fileService.SaveItems(_collectionId, new List<ItemModel>(Items));
        }

        private void DeleteItem(ItemModel item)
        {
            Items.Remove(item);
            _fileService.SaveItems(_collectionId, new List<ItemModel>(Items));
        }
    }
}