using GTA;
using GTA.Math;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TruckSimulatorV.constants;
using TruckSimulatorV.map.interfaces;

namespace TruckSimulatorV
{
    public class StaticBlip: ScriptBlip, IStaticBlip
    {
        public StaticBlip(ScriptBlips.BlipId id, Vector2 coords, BlipSprite sprite, float scale, string name, BlipColor color = BlipColor.White, bool isShortRange=true)
            :base(id, sprite, scale, name, color, isShortRange)
        {
            Coords = coords;
        }

        public Vector2 Coords { get; }
    }
}
