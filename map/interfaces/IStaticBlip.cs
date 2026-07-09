using GTA.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruckSimulatorV.map.interfaces
{
    public interface IStaticBlip: IScriptBlip
    {
        Vector2 Coords { get; }
    }
}
