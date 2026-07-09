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

        public class SettingsSectionName
        {
            public static readonly string KEY_SECTION = "Keys";
        }
        
    }
}
