using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobiiForm.Model
{
    internal class EyePositionData
    {
        public long Timestamp { get; set; }
        public double LeftX { get; set; }
        public double LeftY { get; set; }
        public double LeftZ { get; set; }
        public double RightX { get; set; }
        public double RightY { get; set; }
        public double RightZ { get; set; }
        public bool LeftValid { get; set; }
        public bool RightValid { get; set; }

        public override string ToString()
        {
            return $"Time: {Timestamp}, Left({LeftX:F2},{LeftY:F2},{LeftZ:F2}), Right({RightX:F2},{RightY:F2},{RightZ:F2})";
        }
    }
}
