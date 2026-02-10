using Task8_WallAnalyzer.Interfaces;
using Task8_WallAnalyzer.Models;
using Task8_WallAnalyzer.Utils;

namespace Task8_WallAnalyzer.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly IWallSelectionService _selection;
        private readonly IWallGeometryService _geometry;

        private WallGeometryModel _wall;

        public WallGeometryModel Wall
        {
            get => _wall;
            set => Set(ref _wall, value);
        }

        public RelayCommand PickWallCommand { get; }

        public MainViewModel(
            IWallSelectionService selection,
            IWallGeometryService geometry)
        {
            _selection = selection;
            _geometry = geometry;

            PickWallCommand = new RelayCommand(PickWall);
        }

        private void PickWall()
        {
            var wall = _selection.PickWall();
            if (wall == null) return;

            Wall = _geometry.GetGeometry(wall);
        }
    }
}
