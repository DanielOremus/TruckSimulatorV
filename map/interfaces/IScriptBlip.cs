using GTA;
using GTA.Math;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TruckSimulatorV.constants;

namespace TruckSimulatorV.map.interfaces
{
    public interface IScriptBlip
    {
        ScriptBlips.BlipId Id { get; }
        BlipSprite Sprite { get; }

        float Scale { get; }

        string Name { get; }
        BlipColor Color { get; }

        bool IsShortRange { get; }
    }
}
