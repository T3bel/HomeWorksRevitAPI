using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Plumbing;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6
{
    [Transaction(TransactionMode.Manual)]
    public class ParallelWallsDistanceCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;

            IList<Reference> refs;

            try
            {
                refs = uiDoc.Selection.PickObjects(
                    ObjectType.Element,
                    new WallFilter(),
                    "Выберите две параллельные стены");
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                TaskDialog.Show("Расчет расстояния", "Выбор отменен пользователем.");
                return Result.Cancelled;
            }

            if (refs.Count != 2)
            {
                TaskDialog.Show("Ошибка", "Нужно выбрать ровно две стены.");
                return Result.Failed;
            }

            Wall wall1 = doc.GetElement(refs[0]) as Wall;
            Wall wall2 = doc.GetElement(refs[1]) as Wall;

            if (wall1 == null || wall2 == null)
            {
                TaskDialog.Show("Ошибка", "Выбраны не стены.");
                return Result.Failed;
            }

            XYZ normal1 = wall1.Orientation.Normalize();
            XYZ normal2 = wall2.Orientation.Normalize();

            if (!CheckParallel(normal1, normal2))
            {
                TaskDialog.Show("Результат", "Стены не параллельны.");
                return Result.Failed;
            }

            XYZ mid1 = GetMiddle(wall1);
            XYZ mid2 = GetMiddle(wall2);

            XYZ vectorBetween = mid2 - mid1;

            double distanceInternal = Math.Abs(vectorBetween.DotProduct(normal1));

            double distanceMm = UnitUtils.ConvertFromInternalUnits(
                distanceInternal,
                DisplayUnitType.DUT_MILLIMETERS);

            TaskDialog.Show(
                "Расчет расстояния",
                "Расстояние между стенами: " + Math.Round(distanceMm, 1) + " мм");

            return Result.Succeeded;
        }

        private bool CheckParallel(XYZ v1, XYZ v2)
        {
            double dot = v1.DotProduct(v2);
            double tolerance = 0.001;

            return Math.Abs(Math.Abs(dot) - 1) < tolerance;
        }

        private XYZ GetMiddle(Wall wall)
        {
            LocationCurve loc = wall.Location as LocationCurve;
            if (loc == null) return XYZ.Zero;

            Curve curve = loc.Curve;

            XYZ p1 = curve.GetEndPoint(0);
            XYZ p2 = curve.GetEndPoint(1);

            return (p1 + p2) / 2.0;
        }
    }

    internal class WallFilter : ISelectionFilter
    {
        public bool AllowElement(Element elem)
        {
            return elem is Wall;
        }

        public bool AllowReference(Reference reference, XYZ position)
        {
            return false;
        }
    }
}

