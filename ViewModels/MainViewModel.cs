using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CollectionManager.Models;
using CollectionManager.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace CollectionManager.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly FileDataService _fileService;
        public ObservableCollection<CollectionModel> Collections { get; set; }

        public ICommand AddCollectionCommand { get; }
        public ICommand DeleteCollectionCommand { get; }

        public MainViewModel(FileDataService service)
        {
            _fileService = service;
            Collections = new ObservableCollection<CollectionModel>(_fileService.LoadCollections());
            AddCollectionCommand = new Command(async () => await AddCollection());
            DeleteCollectionCommand = new Command<CollectionModel>(DeleteCollection);
        }

        private async Task AddCollection()
        {
            string name = await App.Current.MainPage.DisplayPromptAsync("Nowa Kolekcja", "Podaj nazwę:");
            if (string.IsNullOrWhiteSpace(name)) return;

            var newCol = new CollectionModel { Name = name, Description = "Moja nowa kolekcja" };
            Collections.Add(newCol);
            _fileService.SaveCollections(new List<CollectionModel>(Collections));
        }

        private void DeleteCollection(CollectionModel col)
        {
            Collections.Remove(col);
            _fileService.SaveCollections(new List<CollectionModel>(Collections));
        }
    }
}