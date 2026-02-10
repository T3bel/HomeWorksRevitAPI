using FamalyPlacment.Models;
using System;
using System.Globalization;
using System.Windows.Data;

namespace FamalyPlacment.ViewModels
{
    internal class PlacementTypeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is PlacementType type)
            {
                switch (type)
                {
                    case PlacementType.Linear:
                        return "Линейный";
                    case PlacementType.Oldfag:
                        return "Трифорс";
                    case PlacementType.Square:
                        return "Квадратный";
                    default:
                        return value != null ? value.ToString() : string.Empty;
                }
            }

            return value != null ? value.ToString() : string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string str)
            {
                switch (str)
                {
                    case "Линейный":
                        return PlacementType.Linear;
                    case "Трифорс":
                        return PlacementType.Oldfag;
                    case "Квадратный":
                        return PlacementType.Square;
                    default:
                        throw new ArgumentException(string.Format("Неизвестный формат размещения: {0}", str));
                }
            }

            throw new ArgumentException("Некорректное значение для конвертации");
        }
    }
}
