using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobiiForm.Model
{
    internal class PupilData
    {
        public long Timestamp { get; set; }
        public float LeftDiameter { get; set; }
        public float RightDiameter { get; set; }
        public double LeftX { get; set; }
        public double LeftY { get; set; }
        public double LeftZ { get; set; }
        public double RightX { get; set; }
        public double RightY { get; set; }
        public double RightZ { get; set; }
        public bool LeftValid { get; set; }
        public bool RightValid { get; set; }
        public bool LeftValidp { get; set; }
        public bool RightValidp { get; set; }

        public override string ToString()
        {
            return $"Time: {Timestamp}, LeftDiameter: {LeftDiameter:F2}, RightDiameter: {RightDiameter:F2}, " +
                   $"LeftPos({LeftX:F2},{LeftY:F2},{LeftZ:F2}), RightPos({RightX:F2},{RightY:F2},{RightZ:F2})";
        }
    }
}
