using TruckSimulatorV.utils;
using GTA;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TruckSimulatorV.config;

namespace TruckSimulatorV.config
{
    public abstract class BaseSection
    {
        public string SectionName { get; }
        protected BaseSection(string name)
        {
            SectionName = name;
        }
        public abstract void InitSection(ScriptSettings settingsFile);
    }
}
