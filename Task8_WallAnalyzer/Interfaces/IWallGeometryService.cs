using Autodesk.Revit.DB;
using Task8_WallAnalyzer.Models;

namespace Task8_WallAnalyzer.Interfaces
{
    public interface IWallGeometryService
    {
        WallGeometryModel GetGeometry(Wall wall);
    }
}
