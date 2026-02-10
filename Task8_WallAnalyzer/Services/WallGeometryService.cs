using Autodesk.Revit.DB;
using Task8_WallAnalyzer.Interfaces;
using Task8_WallAnalyzer.Models;

namespace Task8_WallAnalyzer.Services
{
    public class WallGeometryService : IWallGeometryService
    {
        private const double MinThicknessMm = 120;

        public WallGeometryModel GetGeometry(Wall wall)
        {
            var doc = wall.Document;

            double length = UnitUtils.ConvertFromInternalUnits(
                wall.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH).AsDouble(),
                DisplayUnitType.DUT_MILLIMETERS);

            double height = UnitUtils.ConvertFromInternalUnits(
                wall.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM).AsDouble(),
                DisplayUnitType.DUT_MILLIMETERS);

            double thickness = UnitUtils.ConvertFromInternalUnits(
                wall.Width,
                DisplayUnitType.DUT_MILLIMETERS);

            double volume = UnitUtils.ConvertFromInternalUnits(
                wall.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED).AsDouble(),
                DisplayUnitType.DUT_SQUARE_METERS);

            double area = UnitUtils.ConvertFromInternalUnits(
                wall.get_Parameter(BuiltInParameter.HOST_AREA_COMPUTED).AsDouble(),
                DisplayUnitType.DUT_CUBIC_METERS);

            return new WallGeometryModel
            {
                WallName = wall.Name,
                WallType = doc.GetElement(wall.GetTypeId()).Name,
                Length = length,
                Height = height,
                Thickness = thickness,
                Volume = volume,
                Area = area,
                IsThicknessOk = thickness >= MinThicknessMm
            };
        }
    }
}
