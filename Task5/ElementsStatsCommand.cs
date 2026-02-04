using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using Autodesk.Revit.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Task5
{
    [Transaction(TransactionMode.Manual)]
    public class ElementsStatsCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;

            IList<Reference> picked;

            try
            {
                picked = uiDoc.Selection.PickObjects(
                    ObjectType.Element,
                    new FamilyOnlySelectionFilter(),
                    "Выделите элементы семейства");
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                TaskDialog.Show("Статистика", "Выбор был отменён пользователем.");
                return Result.Cancelled;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }

            Dictionary<string, int> categoryStats = new Dictionary<string, int>();
            int total = 0;

            foreach (Reference r in picked)
            {
                Element el = doc.GetElement(r);
                FamilyInstance fi = el as FamilyInstance;

                if (fi == null) // на всякий случай, хотя фильтр уже есть
                    continue;

                total++;

                string catName = fi.Category != null ? fi.Category.Name : "Без категории";

                if (categoryStats.TryGetValue(catName, out int count))
                {
                    categoryStats[catName] = count + 1;
                }
                else
                {
                    categoryStats.Add(catName, 1);
                }
            }

            StringBuilder report = new StringBuilder();
            report.AppendLine($"Общее количество элементов: {total}");
            report.AppendLine("Распределение по категориям:");

            foreach (var pair in categoryStats)
            {
                report.AppendLine($"{pair.Key} → {pair.Value}");
            }

            TaskDialog.Show("Статистика элементов", report.ToString());

            return Result.Succeeded;
        }
    }

    public class FamilyOnlySelectionFilter : ISelectionFilter
    {
        public bool AllowElement(Element elem)
        {       
            return elem != null && elem.GetType() == typeof(FamilyInstance);
        }

        public bool AllowReference(Reference reference, XYZ position)
        {
            return true;
        }
    }
}
