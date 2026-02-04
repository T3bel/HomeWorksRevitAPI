using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    [Transaction(TransactionMode.Manual)]
    public class Command : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;

            var walls = new FilteredElementCollector(doc)
            .OfClass(typeof(Wall))
            .WhereElementIsNotElementType()
            .Cast<Wall>()
            .ToList();

            if (walls.Count == 0)
            {
                TaskDialog.Show("Ошибка", "В модели нет стен");
                return Result.Succeeded;
            }

            var maxLength = 0d;
            var minLength = double.MaxValue;
            double? sumLenght = 0d;

            ElementId maxLengthWallId = null;
            ElementId minLengthWallId = null;

            foreach (Wall wall in walls)
            {
                double? length = GetWallLength(wall);

                if (!length.HasValue) continue;

                if (length.Value > maxLength)
                {
                    maxLength = length.Value;
                    maxLengthWallId = wall.Id;
                }

                if (length.Value < minLength)
                {
                    minLength = length.Value;
                    minLengthWallId = wall.Id;
                }

                sumLenght += length;
            }


            using (var transaction = new Transaction(doc, "Запись параметров в стены"))
            {
                transaction.Start();

                var longWallComment = doc.GetElement(maxLengthWallId).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
                longWallComment.Set("Самая длинная стена");

                var shortWallComment = doc.GetElement(minLengthWallId).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
                shortWallComment.Set("Самая короткая стена");

                transaction.Commit();
            }
            double maxLengthMm = UnitUtils.ConvertFromInternalUnits(maxLength, DisplayUnitType.DUT_MILLIMETERS);
            double minLengthMm = UnitUtils.ConvertFromInternalUnits(minLength, DisplayUnitType.DUT_MILLIMETERS);
            double averageLengthMm = UnitUtils.ConvertFromInternalUnits((double)sumLenght / walls.Count, DisplayUnitType.DUT_MILLIMETERS);


            TaskDialog.Show("Стены определены",
                $"Всего стен в модели:{walls.Count}\n" +
                $"Средняя длина стен в модели:{averageLengthMm} мм\n"+
                $"Стена {maxLengthWallId.IntegerValue} с наибольшей длиной {maxLengthMm} мм\n" +
                $"Стена {minLengthWallId.IntegerValue} с наименьшей длиной {minLengthMm} мм");
            return Result.Succeeded;
        }

        private double? GetWallLength(Wall wall)
        {
            Parameter lengthParam = wall.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH);
            if (lengthParam != null && lengthParam.HasValue)
            {
                return lengthParam.AsDouble();
            }

            return null;
        }
    }


}
