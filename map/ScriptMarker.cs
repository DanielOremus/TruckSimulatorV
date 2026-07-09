using GTA;
using GTA.Math;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TruckSimulatorV.map.interfaces;

namespace TruckSimulatorV
{
    public readonly struct ScriptMarker: IScriptMarker
    {
        public Vector3 Coords { get; }

        public Vector3 Direction { get;  }

        public Vector3 Rotation { get; }

        public MarkerType Type { get; }

        public Color Color { get; }

        public Vector3 Scale { get; }

        public ScriptMarker(Vector3 coords, Vector3 direction, Vector3 rotation, MarkerType type, Color color, Vector3 scale)
        {
            Coords = coords;
            Direction = direction;
            Rotation = rotation;
            Type = type;
            Color = color;
            Scale = scale;
        }
    }
}
