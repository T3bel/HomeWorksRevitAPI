using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using Task8_WallAnalyzer.Interfaces;

namespace Task8_WallAnalyzer.Services
{
    public class WallSelectionService : IWallSelectionService
    {
        private readonly UIDocument _uiDoc;

        public WallSelectionService(ExternalCommandData data)
        {
            _uiDoc = data.Application.ActiveUIDocument;
        }

        public Wall PickWall()
        {
            var reference = _uiDoc.Selection.PickObject(ObjectType.Element, "Выберите стену");

            return _uiDoc.Document.GetElement(reference) as Wall;
        }
    }
}
