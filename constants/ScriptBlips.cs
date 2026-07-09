using GTA;
using GTA.Math;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TruckSimulatorV.map.interfaces;

namespace TruckSimulatorV.constants
{
    public class ScriptBlips
    {
        public enum BlipId
        {
            JobBlip,
            Truck,
            Trailer
        }
        public static readonly StaticBlip JobBlip = new StaticBlip(BlipId.JobBlip, new Vector2(182f, 2793.5f), BlipSprite.CashPickup,
            1.2f, "Truck Job", BlipColor.Green);
        public static readonly ScriptBlip TruckBlip = new ScriptBlip(BlipId.Truck, BlipSprite.Standard, 1f, "Your Truck", BlipColor.Blue2, false);
        public static readonly ScriptBlip TrailerBlip = new ScriptBlip(BlipId.Trailer, BlipSprite.Objective2, 0.8f, "Trailer", BlipColor.Yellow);
    }
}
