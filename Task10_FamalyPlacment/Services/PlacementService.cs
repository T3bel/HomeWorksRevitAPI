using Autodesk.Revit.DB;
using CSharpFunctionalExtensions;
using FamalyPlacment.Abstractions;
using FamalyPlacment.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FamalyPlacment.Services
{
    public class PlacementService : IPlacementService
    {
        private readonly Document _document;

        public PlacementService(Document document)
        {
            _document = document;
        }

        public Result Place(PlacementType placementType, int count)
        {
            //не нашел в инете норм семейства дерева, поэтому сделал для обобщенной модели
            return Validate(count, placementType)
                .Bind(() => FindGenericModelFamily())
                .Bind(s => PlaceInstances(s, placementType, count));
        }

        private Result Validate(int count, PlacementType placementType)
        {
            if (count <= 0)
                return Result.Failure("Количество должно быть больше 0");

            if (placementType == PlacementType.Linear && count < 2)
                return Result.Failure("Для линии нужно минимум 2 дерева");

            if (placementType == PlacementType.Oldfag && count < 3)
                return Result.Failure("Для трифорса нужно минимум 3 дерева");

            if (placementType == PlacementType.Square && count < 4)
                return Result.Failure("Для квадрата нужно минимум 4 дерева");



            return Result.Success();
        }

        /// <summary>
        /// Поиск дерева, но у меня нет нужного семейства
        /// </summary>
        /// <returns></returns>
        private Result<FamilySymbol> FindTreeFamily()
        {
            
            FamilySymbol familySymbol = new FilteredElementCollector(_document)
                .OfCategory(BuiltInCategory.OST_Planting)
                .OfClass(typeof(FamilySymbol))
                .OfType<FamilySymbol>()
                .FirstOrDefault();

            if (familySymbol == null)
                return Result.Failure<FamilySymbol>("Не найдено семейство дерева для размещения");

            return Result.Success(familySymbol);
        }

        /// <summary>
        /// Обобщенная модель
        /// </summary>
        /// <returns></returns>
        private Result<FamilySymbol> FindGenericModelFamily()
        {
            FamilySymbol familySymbol = new FilteredElementCollector(_document)
                .OfCategory(BuiltInCategory.OST_GenericModel)
                .OfClass(typeof(FamilySymbol))
                .OfType<FamilySymbol>()
                .FirstOrDefault();

            if (familySymbol == null)
                return Result.Failure<FamilySymbol>("Не найдено семейство обобщенной модели");

            if (!familySymbol.IsActive)
            {
                using (Transaction tx = new Transaction(_document, "Activate Family Symbol"))
                {
                    tx.Start();
                    familySymbol.Activate();
                    tx.Commit();
                }
            }

            return Result.Success(familySymbol);
        }


        private Result PlaceInstances(FamilySymbol familySymbol, PlacementType placementType, int count)
        {
            try
            {
                double step = UnitUtils.ConvertToInternalUnits(2, DisplayUnitType.DUT_METERS);
                List<XYZ> points = new List<XYZ>();
                switch (placementType)
                {
                    case PlacementType.Linear:
                        points = GenerateLinear(count, step);
                        break;
                    case PlacementType.Oldfag:
                        points = GenerateTriangle(count, step);
                        break;
                    case PlacementType.Square:
                        points = GenerateSquare(count, step);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();


                }


                var level = new FilteredElementCollector(_document)
                    .OfClass(typeof(Level))
                    .OfType<Level>()
                    .OrderBy(l => l.Elevation)
                    .FirstOrDefault();

                if (level == null)
                    return Result.Failure("Не удалось определить уровень для размещения");

                using (Transaction transaction = new Transaction(_document, "Размещение деревьев"))
                {
                    transaction.Start();

                    if (!familySymbol.IsActive)
                        familySymbol.Activate();

                    foreach (var point in points)
                    {
                        _document.Create.NewFamilyInstance(
                            point,
                            familySymbol,
                            level,
                            Autodesk.Revit.DB.Structure.StructuralType.NonStructural);
                    }

                    transaction.Commit();
                }

                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }

      

        private List<XYZ> GenerateLinear(int count, double step)
        {
            var points = new List<XYZ>();

            for (int i = 0; i < count; i++)
                points.Add(new XYZ(i * step, 0, 0));

            return points;
        }

        private List<XYZ> GenerateTriangle(int count, double step)
        {
            var points = new List<XYZ>();

            int placed = 0;
            int row = 1;

            
            while (placed < count)
            {
                double yOffset = -(row - 1) * step;

                for (int i = 0; i < row && placed < count; i++)
                {
                    double xOffset = (i - (row - 1) / 2.0) * step;
                    points.Add(new XYZ(xOffset, yOffset, 0));
                    placed++;
                }

                row++;
            }

            return points;
        }

        private List<XYZ> GenerateSquare(int count, double step)
        {
            var points = new List<XYZ>();

            int gridSize = (int)Math.Ceiling(Math.Sqrt(count));
            int placed = 0;

            for (int x = 0; x < gridSize && placed < count; x++)
            {
                for (int y = 0; y < gridSize && placed < count; y++)
                {
                    points.Add(new XYZ(x * step, y * step, 0));
                    placed++;
                }
            }

            return points;
        }
    }
}
