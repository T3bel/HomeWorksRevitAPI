using Autodesk.Revit.DB;

namespace Task8_WallAnalyzer.Interfaces
{
    public interface IWallSelectionService
    {
        Wall PickWall();
    }
}
