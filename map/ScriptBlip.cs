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
    public class ScriptBlip: IScriptBlip
    {
        public ScriptBlip(ScriptBlips.BlipId id, BlipSprite sprite, float scale, string name, BlipColor color=BlipColor.White, bool isShortRange=true)
        {
            Id = id;
            Sprite = sprite;
            Scale = scale;
            Name = name;
            Color = color;
            IsShortRange = isShortRange;
        }

        public ScriptBlips.BlipId Id { get; }
        public BlipSprite Sprite { get; }
        public float Scale { get; }
        public string Name { get; }
        public BlipColor Color { get; }
        public bool IsShortRange { get; }
    }
}
