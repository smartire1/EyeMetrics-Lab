using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobiiForm.Model
{
    public class GazeData
    {
        public double X { get; set; }
        public double Y { get; set; }
        public long Timestamp { get; set; }
        public bool IsValid { get; set; }

        public override string ToString()
        {
            return $"X: {X:F2}, Y: {Y:F2}, Time: {Timestamp}";
        }
    }
}
