using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task8_WallAnalyzer.Models
{
    public class WallGeometryModel
    {
        public string WallName { get; set; }
        public string WallType { get; set; }

        public double Length { get; set; }
        public double Height { get; set; }
        public double Thickness { get; set; }

        public double Volume { get; set; }
        public double Area { get; set; }

        public bool IsThicknessOk { get; set; }
    }
}
