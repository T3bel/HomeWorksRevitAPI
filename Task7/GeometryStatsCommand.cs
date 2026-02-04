using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task7
{
    [Transaction(TransactionMode.Manual)]
    public class GeometryStatsCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;

            Element element;

            try
            {
                Reference reference = uiDoc.Selection.PickObject(
                    ObjectType.Element,
                    new SystemFamilyFilter(),
                    "Выберите экземпляр системного семейства");

                element = doc.GetElement(reference);
            }
            catch (OperationCanceledException)
            {
                TaskDialog.Show("Статистика", "Выбор отменен пользователем.");
                return Result.Cancelled;
            }

            if (element == null)
            {
                TaskDialog.Show("Ошибка", "Не удалось получить элемент.");
                return Result.Failed;
            }

            Options options = new Options();
            options.DetailLevel = ViewDetailLevel.Medium;
            options.IncludeNonVisibleObjects = false;

            GeometryElement geometry = element.get_Geometry(options);

            if (geometry == null)
            {
                TaskDialog.Show("Ошибка", "Геометрия элемента недоступна.");
                return Result.Failed;
            }

            double totalVolume = 0;
            double totalArea = 0;
            double edgesLength = 0;

            int facesCount = 0;
            int edgesCount = 0;

            List<Solid> solids = new List<Solid>();
            CollectSolids(geometry, solids);

            if (solids.Count == 0)
            {
                TaskDialog.Show("Ошибка", "У элемента не найдено Solid-ов.");
                return Result.Failed;
            }

            foreach (Solid solid in solids)
            {
                if (solid.Volume <= 0) continue;

                totalVolume += solid.Volume;
                totalArea += solid.SurfaceArea;

                facesCount += solid.Faces.Size;
                edgesCount += solid.Edges.Size;

                foreach (Edge edge in solid.Edges)
                {
                    try
                    {
                        edgesLength += edge.ApproximateLength;
                    }
                    catch { }
                }
            }
                      
            double volumeMeters = UnitUtils.ConvertFromInternalUnits(
                totalVolume, DisplayUnitType.DUT_CUBIC_METERS);

            double areaMeters = UnitUtils.ConvertFromInternalUnits(
                totalArea, DisplayUnitType.DUT_SQUARE_METERS);

            double lengthMeters = UnitUtils.ConvertFromInternalUnits(
                edgesLength, DisplayUnitType.DUT_METERS);

            TaskDialog.Show(
                "Статистика геометрии",
                $"Категория: {element.Category.Name}\n\n" +
                $"Суммарный объем Solid-ов: {Math.Round(volumeMeters, 3)} м³\n" +
                $"Суммарная площадь поверхностей: {Math.Round(areaMeters, 3)} м²\n" +
                $"Количество граней: {facesCount}\n" +
                $"Количество ребер: {edgesCount}\n" +
                $"Суммарная длина ребер: {Math.Round(lengthMeters, 3)} м");

            return Result.Succeeded;
        }

        /// <summary>
        /// Рекурсивный сбор солидов на случай вложенной геометрии
        /// </summary>
        private void CollectSolids(GeometryElement geometry, List<Solid> solids)
        {
            foreach (GeometryObject obj in geometry)
            {
                Solid solid = obj as Solid;
                if (solid != null && solid.Volume > 0)
                {
                    solids.Add(solid);
                    continue;
                }

                GeometryInstance instance = obj as GeometryInstance;
                if (instance != null)
                {
                    GeometryElement instGeom = instance.GetInstanceGeometry();
                    CollectSolids(instGeom, solids);
                }
            }
        }
    }

    internal class SystemFamilyFilter : ISelectionFilter
    {
        public bool AllowElement(Element elem)
        {
            // Разрешаем все, кроме загружаемых семейств
            return !(elem is FamilyInstance);
        }

        public bool AllowReference(Reference reference, XYZ position)
        {
            return false;
        }
    }
}
