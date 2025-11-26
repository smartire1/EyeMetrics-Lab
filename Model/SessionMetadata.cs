using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobiiForm.Model
{
    internal class SessionMetadata
    {
        public string UserName { get; set; }
        public string SessionId { get; set; }
        public string ImageName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public TimeSpan Duration => EndTime - StartTime;
        public int GazePointsCount { get; set; }
        public int InvalidGazePointsCount { get; set; }
        public int numGazePointsOnImage { get; set; }
        public string DeviceModel { get; set; } = "Tobii Eye Tracker 5";
        public string Notes { get; set; } 
    }
}
