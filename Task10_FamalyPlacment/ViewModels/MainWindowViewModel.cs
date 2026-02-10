
using Autodesk.Revit.UI;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CSharpFunctionalExtensions;
using FamalyPlacment.Abstractions;
using FamalyPlacment.Models;
using System.Collections.ObjectModel;

namespace FamalyPlacment.ViewModels
{
    public class MainWindowViewModel : ObservableObject
    {
        private readonly IPlacementService _placementService;
        private PlacementType _selectedPlacementType;
        private int _count;
        private string _statusMessage;

        public MainWindowViewModel(IPlacementService placementService)
        {
            PlaceCommand = new RelayCommand(PlaceFurniture);

            PlacementTypes = new ObservableCollection<PlacementType>
            {
                PlacementType.Linear,
                PlacementType.Oldfag,
                PlacementType.Square
            };

            _placementService = placementService;
        }

        public ObservableCollection<PlacementType> PlacementTypes { get; }

        public PlacementType SelectedPlacementType
        {
            get => _selectedPlacementType;
            set => SetProperty(ref _selectedPlacementType, value);
        }

        public int Count
        {
            get => _count;
            set => SetProperty(ref _count, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public RelayCommand PlaceCommand { get; }

        private void PlaceFurniture()
        {
            CSharpFunctionalExtensions.Result result = _placementService.Place(SelectedPlacementType, Count);
            if (result.IsSuccess)
            {
                StatusMessage = $"Размещено {Count} экземпляров деревьев";
                TaskDialog.Show("Размещение деревьев", StatusMessage);
            }
            else
            {
                StatusMessage = $"Ошибка {result.Error}";
                TaskDialog.Show("Размещение деревьев", result.Error);
            }
        }
    }
}
