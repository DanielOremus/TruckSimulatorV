using GTA;
using GTA.Math;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruckSimulatorV.constants
{
    public class ScriptMarkers
    {
        public static readonly ScriptMarker JobMarker = new ScriptMarker(new Vector3(181f, 2793.5f, 44.6f),
            Vector3.Zero, Vector3.Zero, MarkerType.Cylinder, Color.FromArgb(50, Color.Yellow), new Vector3(1f, 1f, 0.8f));
    }
}
