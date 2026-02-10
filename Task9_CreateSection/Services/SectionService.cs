using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using CreateSection.Abstractions;
using System;
using System.Linq;

namespace CreateSection.Services
{
    internal class SectionService : ISectionService
    {
        private readonly ExternalCommandData _commandData;

        public SectionService(ExternalCommandData commandData)
        {
            _commandData = commandData;
        }

        private BoundingBoxXYZ CreateSectionBox(XYZ sizes, double widthOffset, double heightOffset, double depthOffset, Transform transform)
        {
            
            var sectionBox = new BoundingBoxXYZ();
            sectionBox.Transform = transform;
            sectionBox.Min = new XYZ(
                -sizes.X / 2 - widthOffset,    
                -sizes.Y / 2 - heightOffset,  
                -sizes.Z / 2 - depthOffset);  
            sectionBox.Max = new XYZ(
                sizes.X / 2 + widthOffset,
                sizes.Y / 2 + heightOffset,
                sizes.Z / 2 + depthOffset);
            return sectionBox;
        }

        public bool CreateSection(
            FamilyInstance instance,
            double widthOffsetMm,
            double depthOffsetMm,
            double heightOffsetMm,
            string sectionName)
        {
            var doc = _commandData.Application.ActiveUIDocument.Document;
            var bbox = instance.get_BoundingBox(null);

            if (bbox == null) return false;

            var center = (bbox.Min + bbox.Max) / 2;
            var size = bbox.Max - bbox.Min;

            
            bool sideIsFront = (bbox.Max.Y - bbox.Min.Y) > (bbox.Max.X - bbox.Min.X);

            
            Transform transform1 = Transform.CreateTranslation(XYZ.Zero);
            transform1.Origin = center;
            transform1.BasisX = (XYZ.BasisZ.CrossProduct(XYZ.BasisY)).Normalize();
            transform1.BasisY = XYZ.BasisZ;
            transform1.BasisZ = XYZ.BasisY;

            Transform transform2 = Transform.CreateTranslation(XYZ.Zero);
            transform2.Origin = center;
            transform2.BasisX = (XYZ.BasisZ.CrossProduct(XYZ.BasisX)).Normalize();
            transform2.BasisY = XYZ.BasisZ;
            transform2.BasisZ = XYZ.BasisX;

            Transform transformTop = Transform.CreateTranslation(XYZ.Zero);
            transformTop.Origin = center;

            Transform transformFront, transformSide;

            
            if (sideIsFront)
            {
                transformFront = transform2;
                transformSide = transform1;
                transformTop.BasisX = XYZ.BasisY;
                transformTop.BasisY = (-XYZ.BasisZ.CrossProduct(XYZ.BasisY)).Normalize();
                transformTop.BasisZ = -XYZ.BasisZ;
            }
            else
            {
                transformFront = transform1;
                transformSide = transform2;
                transformTop.BasisX = XYZ.BasisX;
                transformTop.BasisY = (-XYZ.BasisZ.CrossProduct(XYZ.BasisX)).Normalize();
                transformTop.BasisZ = -XYZ.BasisZ;
            }

            
            double widthOffset = UnitUtils.ConvertToInternalUnits(widthOffsetMm, DisplayUnitType.DUT_MILLIMETERS);
            double heightOffset = UnitUtils.ConvertToInternalUnits(heightOffsetMm, DisplayUnitType.DUT_MILLIMETERS);
            double depthOffset = UnitUtils.ConvertToInternalUnits(depthOffsetMm, DisplayUnitType.DUT_MILLIMETERS);

            XYZ sizesFront, sizesSide, sizesTop;

            if (sideIsFront)
            {
                sizesFront = new XYZ(size.Y, size.Z, size.X); 
                sizesSide = new XYZ(size.X, size.Z, size.Y); 
                sizesTop = new XYZ(size.Y, size.X, size.Z);  
            }
            else
            {
                sizesFront = new XYZ(size.X, size.Z, size.Y);
                sizesSide = new XYZ(size.Y, size.Z, size.X);
                sizesTop = new XYZ(size.X, size.Y, size.Z);
            }

            var sectionBoxFront = CreateSectionBox(sizesFront, widthOffset, heightOffset, depthOffset, transformFront);
            var sectionBoxSide = CreateSectionBox(sizesSide, widthOffset, heightOffset, depthOffset, transformSide);
            var sectionBoxTop = CreateSectionBox(sizesTop, widthOffset, heightOffset, depthOffset, transformTop);

            var viewType = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewFamilyType))
                .OfType<ViewFamilyType>()
                .FirstOrDefault(x => x.ViewFamily == ViewFamily.Section);

            if (viewType == null) return false;

            try
            {
                using (var transaction = new Transaction(doc, "Создание разрезов"))
                {
                    transaction.Start();

                    var frontView = ViewSection.CreateSection(doc, viewType.Id, sectionBoxFront);
                    frontView.Name = $"{sectionName} - Спереди";

                    var sideView = ViewSection.CreateSection(doc, viewType.Id, sectionBoxSide);
                    sideView.Name = $"{sectionName} - Сбоку";

                    var topView = ViewSection.CreateSection(doc, viewType.Id, sectionBoxTop);
                    topView.Name = $"{sectionName} - Сверху";

                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Ошибка", $"Не удалось создать сечения: {ex.Message}");
                return false;
            }

            return true;
        }
    }
}
