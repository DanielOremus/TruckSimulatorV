using GTA;
using GTA.Math;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruckSimulatorV.config
{
    public static class Constants
    {
        public static readonly string SCRIPT_NAME = "TruckSimulatorV";
        public static readonly string CONFIG_FILE_PATH = $"scripts\\{SCRIPT_NAME}.ini";
        public static readonly string LOGS_FILE_PATH = $"scripts\\{SCRIPT_NAME}.log";

        public class Marker
        {
            public static readonly Vector3 COORDS = new Vector3(181f, 2793.5f, 44.6f);

            public static readonly Vector3 DIRECTION = Vector3.Zero;

            public static readonly Vector3 ROTATION = Vector3.Zero;

            public static readonly MarkerType TYPE = MarkerType.Cylinder;

            public static readonly Color COLOR = Color.FromArgb(50, Color.Yellow);

            public static readonly Vector3 SCALE = new Vector3(1f,1f,0.8f);
        }

        public class Blip
        {
            public static readonly Vector2 COORDS = new Vector2(182f, 2793.5f);

            public static readonly BlipSprite SPRITE = BlipSprite.Truck;

            public static readonly float SCALE = 0.8f;

            public static readonly string NAME = "Truck Job";
        }
        public class SettingsSectionName
        {
            public static readonly string KEY_SECTION = "Keys";
        }
        
    }
}
