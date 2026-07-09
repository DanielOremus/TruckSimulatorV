using GTA;
using GTA.Math;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruckSimulatorV.map.interfaces
{
    public interface IScriptMarker
    {
        Vector3 Coords { get; }

        Vector3 Direction { get; }

        Vector3 Rotation { get; }

        MarkerType Type { get; }

        Color Color { get; }

        Vector3 Scale { get; }
    }
}
